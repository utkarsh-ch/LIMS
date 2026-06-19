declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')


select an.cas, an.name, asff.ReportFileFormat, asff.ReportPercent, it.name as ItemType, ic.Name as ItemCategory,
tc.name as TestCategory, pc.name as PotencyCategory, 
(case asff.Inhaled 
   when 0 then 'NON-INHALED'
   when 1 then 'INHALED'
   else null
end
) as InhalationCategory,
(case asff.Solvent 
when 0 then 'NON-SOLVENT'
   when 1 then 'SOLVENT'
   else null
end
), 
clc.name as LicenseCategory, clt.name as LicenseType
--select p.name, an.name, asff.*
--select count(1)
from [AZLIMSQA].NCLimsQA.dbo.analyteStateFileFormat asff
join [AZLIMSQA].NCLimsQA.dbo.analyte an on asff.AnalyteId = an.id
left join [AZLIMSQA].NCLimsQA.dbo.itemtype it on asff.ItemTypeId = it.id
left join [AZLIMSQA].NCLimsQA.dbo.itemcategory ic on asff.ItemCategoryId = ic.id
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on asff.TestCategoryId = tc.id
left join [AZLIMSQA].NCLimsQA.dbo.PotencyCategory pc on asff.PotencyCategoryId = pc.id
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on asff.ClientLicenseTypeId = clt.id
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory clc on asff.ClientLicenseCategoryId = clc.id
where asff.stateid = @stateid
order by an.name

--select count(1)
--from analytelimit alm
--join analyte an on alm.AnalyteId = an.id
--where alm.stateid = @stateid


