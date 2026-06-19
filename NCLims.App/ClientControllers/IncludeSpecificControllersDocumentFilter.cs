using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

public class IncludeSpecificControllersDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // Define the tags to include
        var includeTags = new[] { "Analytes", "Tests", "Bulk Export", "Potency Review", "Clients", "Users" };

        // Filter paths based on the specified tags
        var pathsToKeep = swaggerDoc.Paths
            .Where(p => context.ApiDescriptions.Any(apiDesc =>
                includeTags.Any(tag => apiDesc.ActionDescriptor.EndpointMetadata.OfType<SwaggerOperationAttribute>()
                    .Any(attr => attr.Tags.Contains(tag)) &&
                    p.Key.Contains(apiDesc.RelativePath))))
            .Select(p => p.Key)
            .ToList();

        // Remove paths that are not in the specified tags
        foreach (var path in swaggerDoc.Paths.Keys.Except(pathsToKeep).ToList())
        {
            swaggerDoc.Paths.Remove(path);
        }
    }
}