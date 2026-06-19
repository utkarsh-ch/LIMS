# Legacy Routes Update Guide

Based on the database navigation items, here are the pages that need `/legacy/` routes added:

## ✅ Completed:
1. **Manifests** → `/mnt/c/git/lims6000/lims6000/NCLims.App/Pages/Receiving/Manifests/Manifests.razor`
   - Added: `@page "/legacy/manifests"` and `@page "/legacy/manifests/{clientId}"`

2. **MetrcManifests** → `/mnt/c/git/lims6000/lims6000/NCLims.App/Pages/Receiving/MetrcManifest/MetrcManifests.razor`
   - Added: `@page "/legacy/metrcmanifests"`

3. **Clients** → `/mnt/c/git/lims6000/lims6000/NCLims.App/Pages/Receiving/Clients/Clients.razor`
   - Added: `@page "/legacy/clients"`

4. **Users** → `/mnt/c/git/lims6000/lims6000/NCLims.App/Pages/Admin/Users/Users.razor`
   - Added: `@page "/legacy/users"`

## 🔄 Still Need Routes:

5. **ImportManifest** → Need to find the page
6. **prep-batch-assign-samples** → Need to find the page
7. **analytical-batch-in-process** → Need to find the page  
8. **analytical-review** → Need to find the page
9. **Purchased-Reagent** → Need to find the page
10. **Prepared-Reagent** → Need to find the page
11. **Durable-Asset** → Need to find the page
12. **Asset-Mapping** → Need to find the page
13. **SudokuTables** → `/mnt/c/git/lims6000/lims6000/NCLims.App/Pages/Admin/SudokuTables/Sudoku.razor`
14. **Instrument-Management** → Need to find the page
15. **Menu** → Need to find the page

## Next Steps:
1. Find the corresponding Blazor pages for the remaining URLs
2. Add `@page "/legacy/{url}"` to each page
3. Test the navigation from React to verify routes work
4. Create any missing pages if needed

## Pattern to Add:
For each page, add this line after the existing `@page` directive:
```razor
@page "/legacy/{database-url-lowercased}"
```