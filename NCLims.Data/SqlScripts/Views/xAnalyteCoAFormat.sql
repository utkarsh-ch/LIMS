USE [NCLimsQALocal]
GO

/****** Object:  View [dbo].[xExportAnalyteCoAFormats]    Script Date: 4/6/2023 10:34:09 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



ALTER view [dbo].[xExportAnalyteCoAFormats]
as
select an.Cas, 
an.Name as Analyte, 
acoa.CoaName,
acoa.CoaOrder,
acoa.BoldStyle,
acoa.SuperScript,
it.Name as ItemType, 
ic.Name as ItemCategory, 
tc.name as TestCategory,
pc.Name as PotencyCategory,
case Inhaled
  when 0 then 'NON-INHALED'
  when 1 then 'INHALED'
  else null
end as Inhalation,
case acoa.Solvent
  when 0 then 'NON-SOLVENT'
  when 1 then 'SOLVENT'
  else null
end as Solvent,
clc.Name as LicenseCategory,
clt.Name as LicenseType,
case Retest
  when 0 then 'NON-RETEST'
  when 1 then 'RETEST'
end as Retest,
l.Slug as Lab
from AnalyteCoAFormat acoa
join analyte an on acoa.AnalyteId = an.Id
join lab l on acoa.labId = l.id
left join ItemType it on acoa.ItemTypeId = it.id
left join ItemCategory ic on acoa.ItemCategoryId = ic.id
left join TestCategory tc on acoa.TestCategoryId = tc.id
left join PotencyCategory pc on acoa.PotencyCategoryId = pc.id
left join ClientLicenseCategory clc on acoa.ClientLicenseCategoryId = clc.Id
left join ClientLicenseType clt on acoa.ClientLicenseTypeId = clt.id
GO


