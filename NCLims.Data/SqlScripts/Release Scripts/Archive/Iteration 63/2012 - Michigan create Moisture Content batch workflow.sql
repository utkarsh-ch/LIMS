  DECLARE @panelId int
  Begin Tran

  DECLARE @analyteId int = (select id from Analyte where Cas='MOICON')
  DECLARE @labId int = (select id from lab where slug = 'NCTLM')

  ------ Panel Table -----------
  Insert into Panel (Active, Deleted, Name, CreatedOn, ModifiedOn, LabId, PlantSop, ScaleFactor, SignificantDigits
  , PanelType, Units, PanelGroupName, Slug, CcTestPackageId, CcCategoryName, MeasuredUnits, QualitativeFirst,
  RequiresMoistureContent, DecimalFormatType, NonPlantSop, AllowPartialAnalytes)
  values(1,0,'Moisture Content',GETUTCDATE(),GETUTCDATE(),@labId,'SOP-999',1,3,5,'%','Moisture Content',
  'MC',42262,'Moisture','%',0,0,1,'NCTL SOP-107',0)
  SET @panelId = SCOPE_IDENTITY()


  ------ PanelAnalyte Table -----------
   Insert into PanelAnalyte(PanelId, AnalyteId, CreatedOn, ModifiedOn, ComputeReplicate, EffectiveEndDate,
   EffectiveStartDate, Active, Deleted, ForceLoqsToNull, ForceManualPresenceToFalse, ComputeAggregate)
   values (@panelId,@analyteId,GETUTCDATE(),GETUTCDATE(),0,'9999-12-31 23:59:59.9999999','0001-01-01 00:00:00.0000000',0,0,0,0,0)

   ------ AnalyteCoAFormat Table -----------
   Insert into AnalyteCoAFormat (Active, Deleted, AnalyteId, CoaOrder, BoldStyle, LabId, CreatedOn,
   ModifiedOn, EffectiveOn, Retest)
   values(1,0,@analyteId,0,0,@labId,GETUTCDATE(),GETUTCDATE(),GETUTCDATE(),0)

   ------ InstrumentType Table -----------
   Insert into InstrumentType(Active, Deleted, Name, MeasurementType, DataFolder, LabId, InstrumentFileParser,
	CreatedOn, ModifiedOn)
	values(1,0 ,'Moisture Oven','Moisture Content','Moisture',@labId,8,GETUTCDATE(),GETUTCDATE())

	----- Updation of CcTestPackageId in Panel table -----------
	Update Panel
	set CcTestPackageId='79731'
	where Slug='MC' and LabId=@labId

	-- commit
	-- rollback

