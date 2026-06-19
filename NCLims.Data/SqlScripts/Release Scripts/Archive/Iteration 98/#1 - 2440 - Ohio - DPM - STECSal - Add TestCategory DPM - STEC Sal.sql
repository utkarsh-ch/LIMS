-- Deployed to Productionn 05/22/2025

--BEGIN TRAN 
---- Commit
--DECLARE @StateId int = (Select Id from State Where Abbreviation = 'OH')
--DECLARE @LabId int = (Select Id from Lab Where Slug = 'NCTL')

--INSERT INTO TestCategory (Active, Deleted, Name, Description, StateId, CreatedOn)
--VALUES 
--(1, 0, 'Dispensary Plant Material - STEC/Sal', NULL, @StateId, getdate())

--DECLARE @TestCategoryId int = (Select SCOPE_IDENTITY())

--DECLARE @InstrumentTypeId int = (select Id from InstrumentType where Name = '3M Petrifilm' and LabId = @LabId)


--INSERT INTO [Panel] (
--    [Active],
--    [Deleted],
--    [Name],
--    [CreatedOn],
--    [LabId],
--    [ScaleFactor],
--    [SignificantDigits],
--    [PanelType],
--    [DefaultDilution],
--	[DefaultExtractionVolumeMl],
--    [PanelGroupName],
--    [Slug],
--    [QualitativeFirst],
--    [RequiresMoistureContent],
--    [DecimalFormatType],
--    [TestCategoryId],
--    [AllowPartialAnalytes]
--)
--VALUES (
--    1, -- Active (1 for active)
--    0, -- Deleted (0 for not deleted)
--   'Dispensary Plant Material - STEC/Sal', -- Name
--    GETDATE(), -- CreatedOn (current date/time)
--    @LabId, -- LabId
--    0, -- ScaleFactor
--    0, -- SignificantDigits
--    0, -- PanelType
--    0, -- DefaultDilution
--    0, -- DefaultExtractionVolumeMl
--    'STEC/Sal', -- PanelGroupName
--    'DPMSTECSAL', -- Slug
--    0, -- QualitativeFirst (0 for false)
--    0, -- RequiresMoistureContent (0 for false)
--    1, -- DecimalFormatType
--    @TestCategoryId, -- TestCategoryId (matching one from previous table)
--    0 -- AllowPartialAnalytes (0 for false)
--);

--DECLARE @ParentPanelId int = (Select SCOPE_IDENTITY())

--INSERT INTO [Panel] (
--    [Active],
--    [Deleted],
--    [Name],
--    [CreatedOn],
--    [LabId],
--    [PlantSop],
--    [ScaleFactor],
--    [SignificantDigits],
--    [PanelType],
--    [Units],
--    [DefaultDilution],
--    [InstrumentTypeId],
--    [DefaultExtractionVolumeMl],
--    [PanelGroupName],
--    [Slug],
--    [MeasuredUnits],
--    [QualitativeFirst],
--    [RequiresMoistureContent],
--    [DecimalFormatType],
--    [TestCategoryId],
--    [NonPlantSop],
--    [AllowPartialAnalytes]
--)
--VALUES (
--    1, -- Active (1 for active)
--    0, -- Deleted (0 for not deleted)
--    'STEC/Salmonella', -- Name
--    GETDATE(), -- CreatedOn (current date/time)
--    @LabId, -- LabId
--    'NCTL SOP-101', -- PlantSop
--    1, -- ScaleFactor
--    0, -- SignificantDigits
--    22, -- PanelType
--    'cfu/g', -- Units
--    1.0, -- DefaultDilution
--    @InstrumentTypeId, -- InstrumentTypeId
--    0.01, -- DefaultExtractionVolumeMl
--    'STEC/Sal', -- PanelGroupName
--    'STECSAL', -- Slug
--    'cfu/g', -- MeasuredUnits
--    0, -- QualitativeFirst (0 for false)
--    0, -- RequiresMoistureContent (0 for false)
--    1, -- DecimalFormatType
--    @TestCategoryId, -- TestCategoryId (matching one from previous table)
--    'NCTL SOP-101', -- NonPlantSop
--    0 -- AllowPartialAnalytes (0 for false)
--);
--DECLARE @ChildPanelId int = (Select SCOPE_IDENTITY())

--Insert Into PanelPanel(ParentPanelId, ChildPanelId, CreatedOn)
--Select @ParentPanelId, @ChildPanelId, getdate()

--DECLARE @StecAnalyteId int = (select Id from Analyte where Cas='STEC')

--DECLARE @SalmAnalyteId int = (select Id from Analyte where Cas = 'SALM')

--Insert Into PanelAnalyte(PanelId, AnalyteId, ComputeReplicate, Active, Deleted, ForceLoqsToNull, ForceManualPresenceToFalse, ComputeAggregate)
--Select @ChildPanelId, @StecAnalyteId, 0, 1, 0, 0, 0, 0

--Insert Into PanelAnalyte(PanelId, AnalyteId, ComputeReplicate, Active, Deleted, ForceLoqsToNull, ForceManualPresenceToFalse, ComputeAggregate)
--Select @ChildPanelId, @SalmAnalyteId, 0, 1, 0, 0, 0, 0
