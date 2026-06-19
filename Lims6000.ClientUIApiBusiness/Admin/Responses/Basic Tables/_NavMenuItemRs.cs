using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

// This is a deletable table.  Rows can be hard-deleted in the UI.
public partial class NavMenuItemRs
{
    public static async Task<List<NavMenuItemRs>> FetchNavItems(IQueryable<NavMenuItem> query)
    {
        var flatItems = await query
            .Select(q => new NavMenuItemRs()
            {
                NavMenuItemId = q.Id,
                ParentNavMenuItemId = q.ParentItemId,
                MenuKey = q.MenuKey.ToString(),
                Name = q.Name,
                Slug = q.Slug,
                Url = q.Url,
                UrlArgs = q.UrlArgs,
                Icon = q.Icon,
                Order = q.Order,
                SpecialProcessingMethod = q.SpecialProcessingMethod,
                SpecialProcessingArgs = q.SpecialProcessingArgs,
                PageTitle = q.PageTitle,
                LabId = q.LabId,
                ChildItems = new List<NavMenuItemRs>() // Ensure childItems is always present
            }).ToListAsync();

        var hierarchy = flatItems
            .Where(fi => fi.ParentNavMenuItemId is null)
            .ToList();

        // Assemble the items in their hierarchy.
        foreach (var fi in flatItems)
        {
            var childItems = flatItems
                .Where(it => it.ParentNavMenuItemId == fi.NavMenuItemId)
                .ToList();

            fi.ChildItems = childItems;
        }
        return hierarchy;
    }

    /// <summary>
    /// Deletes NavMenuItem records that aren't present in the responses list
    /// </summary>
    public static void Delete(
        List<NavMenuItemRs> responses,
        List<NavMenuItem> existingItems,
        NCLimsContext context)
    {
        // This implementation is recursive to handle the hierarchical nature of NavMenuItems
        Delete(responses, existingItems, context, null);
    }

    /// <summary>
    /// Recursive helper method to delete NavMenuItems
    /// </summary>
    private static void Delete(
        List<NavMenuItemRs> responses,
        List<NavMenuItem> existingItems,
        NCLimsContext context,
        int? parentId)
    {
        // Get all existing items with this parent
        var existingWithParent = existingItems.Where(e => e.ParentItemId == parentId).ToList();

        // Get all response items with this parent
        var responsesWithParent = responses.Where(r => r.ParentNavMenuItemId == parentId).ToList();

        // Find items to delete (those that exist in DB but not in the responses)
        foreach (var model in existingWithParent)
        {
            var response = responsesWithParent
                .SingleOrDefault(r => r.NavMenuItemId == model.Id);

            if (response is null)
            {
                // This model isn't in the responses, so delete it and all its children
                var childModels = existingItems.Where(e => e.ParentItemId == model.Id).ToList();
                foreach (var child in childModels)
                {
                    context.NavMenuItem.Remove(child);
                }
                context.NavMenuItem.Remove(model);
            }
            else
            {
                // Process children of this item recursively
                Delete(response.ChildItems, existingItems, context, model.Id);
            }
        }
    }

    /// <summary>
    /// Updates or inserts NavMenuItem records from the responses
    /// </summary>
    public static async Task<NavMenuItem> UpsertFromResponse(
        NavMenuItemRs response,
        List<NavMenuItem> existingItems,
        NCLimsContext context)
    {
        if (response == null) throw new ArgumentNullException(nameof(response));
        if (existingItems == null) throw new ArgumentNullException(nameof(existingItems));
        if (context == null) throw new ArgumentNullException(nameof(context));

        Console.WriteLine($"UpsertFromResponse: Processing item '{response.Name}' (ID: {response.NavMenuItemId}, ParentId: {response.ParentNavMenuItemId})");

        NavMenuItem navMenuItem;

        if (response.NavMenuItemId <= 0)
        {
            // New menu item
            navMenuItem = new NavMenuItem();
            context.NavMenuItem.Add(navMenuItem);
        }
        else
        {
            // Find existing menu item
            navMenuItem = existingItems.SingleOrDefault(m => m.Id == response.NavMenuItemId)
                ?? throw new KeyNotFoundException($"NavMenuItem with ID {response.NavMenuItemId} not found");
        }

        // Update properties
        navMenuItem.Name = response.Name ?? string.Empty;
        navMenuItem.Slug = response.Slug ?? string.Empty;
        navMenuItem.LabId = response.LabId;
        navMenuItem.Icon = response.Icon;
        navMenuItem.MenuKey = response.MenuKey != null 
            ? Enum.Parse<NavMenuKey>(response.MenuKey) 
            : throw new InvalidOperationException("Null Menu key");
        navMenuItem.Order = response.Order ?? 0;
        navMenuItem.PageTitle = response.PageTitle;
        navMenuItem.SpecialProcessingArgs = response.SpecialProcessingArgs;
        navMenuItem.SpecialProcessingMethod = response.SpecialProcessingMethod;
        navMenuItem.Url = response.Url;
        navMenuItem.UrlArgs = response.UrlArgs;

        // Handle the parent relationship
        if (response.ParentNavMenuItemId.HasValue)
        {
            if (response.ParentNavMenuItemId.Value > 0)
            {
                // This is referencing an existing parent
                var parentEntity = existingItems.SingleOrDefault(e => e.Id == response.ParentNavMenuItemId.Value);
                if (parentEntity != null)
                {
                    navMenuItem.ParentItemId = parentEntity.Id;
                }
            }
            // For negative parent IDs (new parents), the parent relationship will be established
            // when the parent is processed and sets up the child relationships via navigation properties
        }
        else
        {
            // Parent ID is null - this is a root item
            navMenuItem.ParentItemId = null;
        }

        // Process child items recursively
        if (response.ChildItems != null && response.ChildItems.Any())
        {
            // Initialize the child collection if necessary
            navMenuItem.ChildItems ??= new List<NavMenuItem>();

            foreach (var childResponse in response.ChildItems)
            {
                // Recursively process each child (which will handle the child's properties and its own children)
                var childItem = await UpsertFromResponse(childResponse, existingItems, context);
                
                // Ensure proper parent-child relationship using navigation properties
                // EF Core will handle the foreign key automatically when we set the navigation property
                childItem.ParentItem = navMenuItem;
                
                if (!navMenuItem.ChildItems.Contains(childItem))
                {
                    navMenuItem.ChildItems.Add(childItem);
                }
            }
        }

        Console.WriteLine($"UpsertFromResponse: Completed processing '{response.Name}' - returning entity with ID {navMenuItem.Id}");
        
        return navMenuItem;
    }

    /// <summary>
    /// Applies the EXACT ordering that the user specified in the frontend responses
    /// The frontend sends items in the order the user wants them displayed
    /// </summary>
    public static void NormalizeOrderingFromResponses(List<NavMenuItemRs> responses, List<NavMenuItem> models, int labId)
    {
        // Group responses by parent level (null for root items)
        var responseGroups = responses.GroupBy(r => r.ParentNavMenuItemId);
        
        foreach (var group in responseGroups)
        {
            var parentId = group.Key;
            
            // CRITICAL: Sort by the Order values that came from the frontend
            // These Order values represent the user's intended sequence after reordering
            var sortedResponses = group.OrderBy(r => r.Order ?? int.MaxValue).ToList();
            
            // Assign clean sequential order values (1, 2, 3...) 
            // but preserve the exact sequence the user specified
            for (int i = 0; i < sortedResponses.Count; i++)
            {
                var response = sortedResponses[i];
                
                // Find the corresponding model entity to update
                NavMenuItem model = null;
                if (response.NavMenuItemId > 0)
                {
                    // Existing item - find by ID
                    model = models.FirstOrDefault(m => m.Id == response.NavMenuItemId);
                }
                else
                {
                    // New item - find by name and parent matching
                    model = models.FirstOrDefault(m => m.Name == response.Name && 
                                                      m.LabId == labId && 
                                                      (m.ParentItemId == parentId || (m.ParentItemId == null && parentId == null)));
                }
                
                // Set the normalized sequential order based on user's intended position
                if (model != null)
                {
                    model.Order = i + 1; // Clean 1-based sequential ordering
                }
            }
        }
    }

    /// <summary>
    /// Validate NavMenuItem record against business rules
    /// </summary>
    public static ValidationResult Validate(NavMenuItemRs navMenuItemRs, List<NavMenuItemRs> existingItems, int labId)
    {
        var validator = new NavMenuItemRsValidator(existingItems, labId);
        var validationResult = validator.Validate(navMenuItemRs);

        var result = new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };

        // Also validate all child items
        if (navMenuItemRs.ChildItems != null && navMenuItemRs.ChildItems.Any())
        {
            foreach (var child in navMenuItemRs.ChildItems)
            {
                var childResult = Validate(child, existingItems, labId);
                if (!childResult.IsValid)
                {
                    result.IsValid = false;
                    result.Errors.AddRange(childResult.Errors);
                }
            }
        }

        return result;
    }
}

/// <summary>
/// Validator for NavMenuItemRs
/// </summary>
public class NavMenuItemRsValidator : AbstractValidator<NavMenuItemRs>
{
    private readonly List<NavMenuItemRs> _existingItems;
    private readonly int _labId;

    public NavMenuItemRsValidator()
    {
    }

    public NavMenuItemRsValidator(List<NavMenuItemRs> existingItems, int labId)
    {
        _existingItems = existingItems;
        _labId = labId;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(50).WithMessage("Name cannot exceed 50 characters");

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug is required")
            .MaximumLength(50).WithMessage("Slug cannot exceed 50 characters");

        RuleFor(x => x.PageTitle)
            .NotEmpty().WithMessage("Page title is required")
            .MaximumLength(250).WithMessage("Page title cannot exceed 250 characters");

        RuleFor(x => x.MenuKey)
            .NotEmpty().WithMessage("Menu key is required");

        RuleFor(x => x.Order)
            .NotNull().WithMessage("Order is required");

        RuleFor(x => x.LabId)
            .Equal(_labId).WithMessage($"Lab ID must equal {_labId}");

        RuleFor(x => x.Url)
            .MaximumLength(250).WithMessage("URL cannot exceed 250 characters");

        RuleFor(x => x.UrlArgs)
            .MaximumLength(250).WithMessage("URL arguments cannot exceed 250 characters");

        RuleFor(x => x.Icon)
            .MaximumLength(500).WithMessage("Icon cannot exceed 500 characters");

        RuleFor(x => x.SpecialProcessingMethod)
            .MaximumLength(250).WithMessage("Special processing method cannot exceed 250 characters");

        RuleFor(x => x.SpecialProcessingArgs)
            .MaximumLength(500).WithMessage("Special processing arguments cannot exceed 500 characters");

        // Enforce uniqueness of Name within a lab
        RuleFor(x => x)
            .Must((item, _) => !HasDuplicateName(item, _existingItems))
            .WithMessage("The name must be unique within a lab");

        // Enforce uniqueness of Slug within a lab
        RuleFor(x => x)
            .Must((item, _) => !HasDuplicateSlug(item, _existingItems))
            .WithMessage("The slug must be unique within a lab");
    }

    /// <summary>
    /// Check if there's another menu item with the same name in the lab
    /// </summary>
    private bool HasDuplicateName(NavMenuItemRs item, IEnumerable<NavMenuItemRs> existingItems)
    {
        return existingItems.Any(x =>
            x.Name == item.Name &&
            x.LabId == item.LabId &&
            // Don't flag the item as a duplicate of itself when updating
            x.NavMenuItemId != item.NavMenuItemId);
    }

    /// <summary>
    /// Check if there's another menu item with the same slug in the lab
    /// </summary>
    private bool HasDuplicateSlug(NavMenuItemRs item, IEnumerable<NavMenuItemRs> existingItems)
    {
        return existingItems.Any(x =>
            x.Slug == item.Slug &&
            x.LabId == item.LabId &&
            // Don't flag the item as a duplicate of itself when updating
            x.NavMenuItemId != item.NavMenuItemId);
    }
}