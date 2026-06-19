/* 
    Story: 1402 - Mich - Homogeneity - CSV - the reportable result is not on the CSV
     * Task: 1406: Change data in AnalyteStateFileFormat to point to rdsValue for homogeneity
*/

/*
     Task: 1406: Change data in AnalyteStateFileFormat to point to rdsValue for homogeneity
*/

select a.Cas, a.Name, asff.ReportFileFormat, tc.Name
   from AnalyteStateFileFormat asff
   join Analyte a on asff.AnalyteId = a.Id
   join TestCategory tc on asff.TestCategoryId = tc.Id
  where a.Cas = '1972-08-3_'
  order by tc.Name -- Contains [!value!]

begin tran

update asff
set ReportFileFormat = '[!date!],[!metrcid!],Homogeneity (%) Additional,[!rsdValue!],[!passfail!],[!notes!]'
   from AnalyteStateFileFormat asff
   join Analyte a on asff.AnalyteId = a.Id
   join TestCategory tc on asff.TestCategoryId = tc.Id
  where a.Cas = '1972-08-3_'
    and tc.Name = 'Additional Tests'

update asff
set ReportFileFormat = '[!date!],[!metrcid!],Homogeneity (%) Infused Beverages,[!rsdValue!],[!passfail!],[!notes!]'
   from AnalyteStateFileFormat asff
   join Analyte a on asff.AnalyteId = a.Id
   join TestCategory tc on asff.TestCategoryId = tc.Id
  where a.Cas = '1972-08-3_'
    and tc.Name = 'Infused Beverages'

update asff
set ReportFileFormat = '[!date!],[!metrcid!],Homogeneity (%) R&D Testing,[!rsdValue!],[!passfail!],[!notes!]'
   from AnalyteStateFileFormat asff
   join Analyte a on asff.AnalyteId = a.Id
   join TestCategory tc on asff.TestCategoryId = tc.Id
  where a.Cas = '1972-08-3_'
    and tc.Name = 'Research/Development'

select a.Cas, a.Name, asff.ReportFileFormat, tc.Name
   from AnalyteStateFileFormat asff
   join Analyte a on asff.AnalyteId = a.Id
   join TestCategory tc on asff.TestCategoryId = tc.Id
  where a.Cas = '1972-08-3_'
  order by tc.Name -- Contains [!rsdValue!]

 --rollback
 --commit