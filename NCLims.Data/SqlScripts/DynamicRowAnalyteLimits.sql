-- MI  AnalyteLimit Dynamic Row Analysis
 select p.name, p.slug, al.Id as AnalyteLimitId, a.Id as AnalyteId, a.Cas, a.Name, al.UpperLimit, al.ServingLimitMg, al.ContainerLimitMg, it.Name as ItemType, ic.Name as ItemCategory, tc.Name as TestCategory, pc.Name as PotencyCategory, al.Inhaled as InhalationCategory, al.Solvent as SolventCategory, clc.Name as LicenseCategory, clt.Name as LicenseType --, al.ItemTypeId, al.ItemCategoryId, al.TestCategoryId, al.PotencyCategoryId, al.Inhaled, al.Solvent, al.ClientLicenseCategoryId, al.ClientLicenseTypeId
   from AnalyteLimit al
   join Analyte a on al.AnalyteId = a.Id
   left join ItemType it on al.ItemTypeId = it.Id
   left join ItemCategory ic on al.ItemCategoryId = ic.Id
   left join TestCategory tc on al.TestCategoryId = tc.Id
   left join PotencyCategory pc on al.PotencyCategoryId = pc.Id
   left join ClientLicenseCategory clc on al.ClientLicenseCategoryId = clc.Id
   left join ClientLicenseType clt on al.ClientLicenseTypeId = clt.Id
   left join PanelAnalyte pa on pa.AnalyteId = a.Id
   left join Panel p on pa.PanelId = p.Id
 where p.Slug = 'Micro' and p.LabId = (select id from Lab where Slug = 'NCTLM')
   and al.StateId = (select id from State where Abbreviation = 'MI')
   --and a.Cas = 'TYAM'
  order by p.Name, a.Name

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

