-- Deployed to Productionn 05/22/2025

--Begin Tran

---- Commit

--DECLARE @LabId int = (Select Id from Lab Where Slug = 'NCTL')

--Insert into InstrumentType(Active, Deleted, Name, MeasurementType, DataFolder, LabId, InstrumentFileParser, CreatedOn)
--Select 1, 0, 'qPCR', 'qPCR', 'qPCR', @LabId, 5, getdate()

--DECLARE @InstrumentTypeId int = (Select SCOPE_IDENTITY())

--DECLARE @StecAnalyteId int = (select Id from Analyte where Cas='STEC')

--DECLARE @SalmAnalyteId int = (select Id from Analyte where Cas = 'SALM')

--Insert Into InstrumentTypeAnalyte(AnalyteId, InstrumentTypeId, AnalyteAlias)
--Select @SalmAnalyteId, @InstrumentTypeId, 'Salmonella'

--Insert Into InstrumentTypeAnalyte(AnalyteId, InstrumentTypeId, AnalyteAlias)
--Select @StecAnalyteId, @InstrumentTypeId, 'STEC'

--Update Panel
--Set InstrumentTypeId = @InstrumentTypeId, PlantSop = 'NCTL SOP-149', NonPlantSop = 'NCTL SOP-149',
--CcTestPackageId=204312, CcCategoryName='Microbials'
--Where Slug='STECSAL' and LabId = @LabId

--update TestCategory
--set CcTestPackageId=204312
--where Name='Dispensary Plant Material - STEC/Sal'