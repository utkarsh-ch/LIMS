/* Don't run this script.   The story has been recalled during QA.

begin tran

declare @labid int = (select id from lab where slug = 'NCTL')
declare @stateId int = (select stateid from lab where slug = 'NCTL')

insert into Analyte (Cas, Name, Computed, LabId, CcCompoundName, Active, deleted)
values
	('31262-38-1', 'delta8-THCV', 0,  @labid, 'd8_thcv', 1, 0)

declare @d8thcvId int = (select id from Analyte where cas = '31262-38-1')

insert into PanelAnalyte (PanelId, AnalyteId, Computed)
values
	(
	(select id from Panel where Name = 'Cannabinoids PP' and LabId = @labid),
	@d8thcvId,
	0),

	(
	(select id from Panel where Name = 'Cannabinoids Flower' and LabId = @labid),
	@d8thcvId,
	0
	)

insert into InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias)
values
	(
	@d8thcvId,
	(select id from InstrumentType where Name = 'Shimadzu HPLC' and LabId = @labid),
	'd8-THCV'
	)

insert into AnalyteCoaFormat (AnalyteId, CoaName, CoaOrder, BoldStyle, LabId, SuperScript, Active, deleted)
values
	(
	@d8thcvId,
	'delta-8-Tetrahydrocannabivarin (delta-8-THCV)', 45, 0, @labid, ' †', 1, 0
	)

insert into InstrumentTypeAnalyteLoq (AnalyteId, InstrumentTypeId, ItemTypeId, InstrumentLLoq, InstrumentULoq, Active, deleted)
values
	(
	@d8thcvId,
	(select id from InstrumentType where Name = 'Shimadzu HPLC' and LabId = @labid),
	(select id from ItemType where name = 'Non-Plant' and StateId = @stateid),
	0.25, null, 1, 0
	),

	(
	@d8thcvId,
	(select id from InstrumentType where Name = 'Shimadzu HPLC' and LabId = @labid),
	(select id from ItemType where name = 'Plant' and StateId = @stateid),
	0.5, null, 1, 0
	)
	
--rollback
--commit

*/



