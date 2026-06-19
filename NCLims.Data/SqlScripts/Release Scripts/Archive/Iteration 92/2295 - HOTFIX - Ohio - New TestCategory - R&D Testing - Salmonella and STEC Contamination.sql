

select * from TestCategory tc where tc.StateId = 2
/* Applied to Production - 03/12/2025 */

 begin tran
 --rollback
 --commit

 insert into TestCategory (Active, Deleted, [Name], StateId) values
 (1, 0, 'R&D Testing - Salmonella and STEC Contamination', (select Id from State where Abbreviation = 'OH'))

select * from TestCategory tc where tc.StateId = 2

 select p.slug,CcTestPackageId, CcCategoryName from Panel p where slug = 'SALSTEC' and LabId = 1001

 insert into Panel 
 (Active, Deleted, [Name], LabId, ScaleFactor, SignificantDigits, PanelType, Slug, QualitativeFirst, RequiresMoistureContent, DecimalFormatType, TestCategoryId, AllowPartialAnalytes, CcTestPackageId, CcCategoryName) values
 (1, 0, 'R&D Testing - Salmonella and STEC Contamination', 1001, 0, 0, 0, 'SALSTEC', 0, 0, 0, 
   (select Id from TestCategory where [Name] = 'R&D Testing - Salmonella and STEC Contamination'),
   0, '42265', 'Microbials')

 select * from Panel p where slug = 'SALSTEC' and LabId = 1001


