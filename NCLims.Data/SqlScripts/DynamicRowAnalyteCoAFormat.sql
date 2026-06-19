-- MI  AnalyteCoAFormat Dynamic Row Analysis
select p.name, p.slug, acf.Id as AnalyteLimitId, a.Id as AnalyteId, a.Cas, a.Name,  acf.CoaName, acf.CoaOrder, acf.Boldstyle, it.Name as ItemType, ic.Name as ItemCategory, tc.Name as TestCategory, pc.Name as PotencyCategory, acf.Inhaled as InhalationCategory, acf.Solvent as SolventCategory, clc.Name as LicenseCategory, clt.Name as LicenseType
   from AnalyteCoAFormat acf
   join Analyte a on acf.AnalyteId = a.Id
   left join ItemType it on acf.ItemTypeId = it.Id
   left join ItemCategory ic on acf.ItemCategoryId = ic.Id
   left join TestCategory tc on acf.TestCategoryId = tc.Id
   left join PotencyCategory pc on acf.PotencyCategoryId = pc.Id
   left join ClientLicenseCategory clc on acf.ClientLicenseCategoryId = clc.Id
   left join ClientLicenseType clt on acf.ClientLicenseTypeId = clt.Id
   left join PanelAnalyte pa on pa.AnalyteId = a.Id
   left join Panel p on pa.PanelId = p.Id
 where p.Slug = 'TERPs' and p.LabId = (select id from Lab where Slug = 'NCTLM')
   and acf.LabId = (select id from Lab where slug = 'NCTLM')
   --and a.Cas = 'TYAM'
  order by p.Name, acf.CoaOrder, a.Name

-- Sample Values used in Dynamic Row
select s.LabSampleNr, p.Name, clc.Id, clc.Name as ClientLicenseCategory, clt.Id, clt.Name as ClientLicenseType, s.Inhaled as Inhaled, 
       ic.Id, ic.Name as ItemCategory, it.Id, it.Name as ItemType, tc.Id, tc.Name as TestCategory, pc.Id, pc.Name as PotencyCategory,
       s.Solvent as Solvent
  from Sample s
  join SamplePanel sp on sp.SampleId = s.Id
  join Panel p on sp.PanelId = p.Id
  join Manifest m on s.ManifestId = m.Id
  left join ClientStateLicense csl on m.ClientStateLicenseId = csl.Id
  left join ClientLicenseType clt on csl.ClientLicenseTypeId = clt.Id
  left join ClientLicenseCategory clc on clt.ClientLicenseCategoryId = clc.Id
  left join ItemCategory ic on s.ItemCategoryId = ic.Id 
  left join ItemType it on ic.ItemTypeId = it.Id
  left join TestCategory tc on sp.TestCategoryId = tc.Id
  left join PotencyCategory pc on s.PotencyCategoryId = pc.Id
 where s.LabSampleNr = 13962
