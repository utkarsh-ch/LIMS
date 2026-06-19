-- Export NavMenuItem data from local database to xImport database on Azure
-- This script exports navigation menu configuration for re-import compatibility
-- It translates ParentItemId to ParentSlug for the xImport staging format

-- ==================================================================================
-- NOTE: Transactions are not used because the target ([AZXIMPORT].XImport) 
--       is always an Azure database accessed via linked server
-- ==================================================================================

-- Create temp table for lab slugs to export
-- Modify this list to include the labs you want to export
declare @labSlugs table (LabSlug nvarchar(50))
insert into @labSlugs values 
    ('NCTL'),
    ('NCTLM')
    -- Add more labs as needed by adding more lines like: ,('LABSLUG')

-- ==================================================================================
-- IMPORTANT: Configuration for Local vs Remote Usage
-- ==================================================================================
-- OPTION 1: Local Development (DEFAULT - SAFE TO COMMIT)
--declare @sourceDb nvarchar(100) = 'NCLimsFeatureLocal.dbo.'

-- ==================================================================================
-- OPTION 2: Azure Remote Usage (DO NOT COMMIT WHEN UNCOMMENTED)
declare @sourceDb nvarchar(100) = 'AZLIMSFEATURE.NCLimsFeature.dbo.'

print 'Starting NavMenuItem export for multiple labs'
print '================================================'

-- Show which labs will be exported
declare @labList nvarchar(500) = ''
select @labList = @labList + LabSlug + ', ' from @labSlugs
set @labList = left(@labList, len(@labList) - 1)
print 'Labs to export: ' + @labList

-- Convert lab slugs to quoted comma-separated list for use in dynamic SQL
declare @labListForSQL nvarchar(500) = ''
select @labListForSQL = @labListForSQL + '''' + LabSlug + ''', ' from @labSlugs
set @labListForSQL = left(@labListForSQL, len(@labListForSQL) - 1)  -- Remove trailing comma

-- Clear existing NavMenuItem data for these labs in xImport
DELETE FROM [AZXIMPORT].XImport.dbo.xNavMenuItems 
WHERE Lab IN (SELECT LabSlug FROM @labSlugs)

print 'Cleared existing NavMenuItem data in xImport for selected labs'
print ''

-- Export NavMenuItem data with ParentSlug translation for all specified labs
-- Uses dynamic SQL to support both local and Azure database sources
declare @sql nvarchar(max) = 
'INSERT INTO [AZXIMPORT].XImport.dbo.xNavMenuItems (
    MenuKey,
    Name,
    Slug,
    Url,
    UrlArgs,
    Icon,
    [Order],
    SpecialProcessingMethod,
    SpecialProcessingArgs,
    PageTitle,
    ParentSlug,  -- Translated from ParentItemId
    Lab          -- Translated from LabId
)
SELECT 
    child.MenuKey,
    child.Name,
    child.Slug,
    child.Url,
    child.UrlArgs,
    child.Icon,
    child.[Order],
    child.SpecialProcessingMethod,
    child.SpecialProcessingArgs,
    child.PageTitle,
    parent.Slug as ParentSlug,  -- Join to parent to get its Slug
    l.Slug as Lab                -- Join to Lab to get its Slug
FROM ' + @sourceDb + 'NavMenuItem child
LEFT JOIN ' + @sourceDb + 'NavMenuItem parent ON child.ParentItemId = parent.Id
JOIN ' + @sourceDb + 'Lab l ON child.LabId = l.Id
WHERE l.Slug IN (' + @labListForSQL + ')
ORDER BY l.Slug, child.[Order], child.Id'

-- Execute the dynamic SQL
exec sp_executesql @sql

declare @totalExported int = @@ROWCOUNT
print 'Exported ' + cast(@totalExported as nvarchar(10)) + ' total NavMenuItem records to xImport'
print ''

-- Verify the export for each lab
print 'Verification by Lab:'
print '--------------------'
declare @currentLab nvarchar(50)
declare @currentCount int

declare lab_cursor cursor for
select LabSlug from @labSlugs order by LabSlug

open lab_cursor
fetch next from lab_cursor into @currentLab

while @@FETCH_STATUS = 0
begin
    select @currentCount = count(*) 
    from [AZXIMPORT].XImport.dbo.xNavMenuItems 
    where Lab = @currentLab
    
    print @currentLab + ': ' + cast(@currentCount as nvarchar(10)) + ' records exported'
    
    fetch next from lab_cursor into @currentLab
end

close lab_cursor
deallocate lab_cursor

print ''
print 'Export Summary:'
print '==============='

-- Show summary statistics
declare @parentCount int, @childCount int
select @parentCount = count(*) 
from [AZXIMPORT].XImport.dbo.xNavMenuItems 
where Lab IN (SELECT LabSlug FROM @labSlugs)
and ParentSlug is null

select @childCount = count(*) 
from [AZXIMPORT].XImport.dbo.xNavMenuItems 
where Lab IN (SELECT LabSlug FROM @labSlugs)
and ParentSlug is not null

print 'Total parent items (top-level): ' + cast(@parentCount as nvarchar(10))
print 'Total child items: ' + cast(@childCount as nvarchar(10))
print 'Total items exported: ' + cast(@totalExported as nvarchar(10))

-- Show sample of exported data for first lab in list
declare @sampleLab nvarchar(50) = (select top 1 LabSlug from @labSlugs order by LabSlug)
print ''
print 'Sample data from ' + @sampleLab + ':'
print '--------------------------------'

select top 3
    Name,
    Slug,
    Url,
    ParentSlug,
    [Order],
    Lab
from [AZXIMPORT].XImport.dbo.xNavMenuItems
where Lab = @sampleLab
and ParentSlug is null
order by [Order]

select top 3
    Name,
    Slug,
    Url,
    ParentSlug,
    [Order],
    Lab
from [AZXIMPORT].XImport.dbo.xNavMenuItems
where Lab = @sampleLab
and ParentSlug is not null
order by [Order]

print ''
print 'Export completed successfully'

/* 
Usage Notes:
============
1. This script exports NavMenuItem data to the xImport database on Azure 
   via the AZXIMPORT linked server. It supports both local and Azure sources.

2. Configuration Options:
   - LOCAL MODE (Default): Uses NCLimsFeatureLocal database as source
   - AZURE MODE: Uses AZLIMSFEATURE.NCLimsFeature database as source
   - Switch modes by commenting/uncommenting the configuration sections at the top
   - No transactions are used since target is always Azure via linked server

3. The export translates:
   - ParentItemId (integer) → ParentSlug (parent's slug value)
   - LabId (integer) → Lab (lab's slug value)

4. Dynamic SQL approach:
   - Uses @sourceDb variable to support different source databases
   - Follows the same pattern as Dudley's DevOps scripts
   - Safe to commit in local configuration

5. To export for different labs, modify the @labSlugs table values.

6. The script includes:
   - Verification queries to confirm export success
   - Sample data display for validation
   - Clear progress reporting

Safety Features:
================
- No transactions used (target is always Azure via linked server)
- Clear configuration comments prevent accidental commits of Azure settings
- Dynamic SQL prevents hardcoded database references

Re-Import Process:
==================
The exported data can be re-imported using the existing import pattern:
1. First pass inserts all items with ParentItemId = null
2. Second pass updates ParentItemId by matching ParentSlug values

This maintains full round-trip compatibility between export and import.
*/