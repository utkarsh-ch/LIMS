declare @stateid int
set @stateid = (select id from [AZLIMSQA].NCLimsQA.dbo.State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')


select p.name as Panel, an.cas, an.name, alm.UpperLimit, alm.ServingLimitMg, alm.ContainerLimitMg, it.name as ItemType, ic.Name as ItemCategory,
tc.name as TestCategory, pc.name as PotencyCategory, 
(case alm.Inhaled 
   when 0 then 'NON-INHALED'
   when 1 then 'INHALED'
   else null
end
) as InhalationCategory,
(case alm.Solvent 
when 0 then 'NON-SOLVENT'
   when 1 then 'SOLVENT'
   else null
end
), 
clc.name as LicenseCategory, clt.name as LicenseType
--select p.name, an.name, alm.*
--select count(1)
from [AZLIMSQA].NCLimsQA.dbo.analytelimit alm
join [AZLIMSQA].NCLimsQA.dbo.analyte an on alm.AnalyteId = an.id
join [AZLIMSQA].NCLimsQA.dbo.panelanalyte pa on pa.AnalyteId = an.id
join [AZLIMSQA].NCLimsQA.dbo.panel p on pa.panelid = p.id and p.labid = @labid
left join [AZLIMSQA].NCLimsQA.dbo.itemtype it on alm.ItemTypeId = it.id
left join [AZLIMSQA].NCLimsQA.dbo.itemcategory ic on alm.ItemCategoryId = ic.id
left join [AZLIMSQA].NCLimsQA.dbo.TestCategory tc on alm.TestCategoryId = tc.id
left join [AZLIMSQA].NCLimsQA.dbo.PotencyCategory pc on alm.PotencyCategoryId = pc.id
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseType clt on alm.ClientLicenseTypeId = clt.id
left join [AZLIMSQA].NCLimsQA.dbo.ClientLicenseCategory clc on alm.ClientLicenseCategoryId = clc.id
where alm.stateid = @stateid
order by p.name, an.name

--select count(1)
--from analytelimit alm
--join analyte an on alm.AnalyteId = an.id
--where alm.stateid = @stateid


