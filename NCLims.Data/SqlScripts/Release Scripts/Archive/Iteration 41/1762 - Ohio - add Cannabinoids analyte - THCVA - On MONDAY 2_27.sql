-- Already executed on prod, staging, qa environments
begin tran

declare @labid int = (select id from lab where slug = 'NCTL')
declare @stateId int = (select stateid from lab where slug = 'NCTL')

insert into Analyte (Cas, Name, Computed, LabId, CcCompoundName, Active, deleted)
values
	('39986-26-0', 'THCVa', 0,  @labid, 'thcva', 1, 0)

declare @thcvaId int = (select id from Analyte where cas = '39986-26-0')

insert into PanelAnalyte (PanelId, AnalyteId, Computed)
values
	(
	(select id from Panel where Name = 'Cannabinoids PP' and LabId = @labid),
	@thcvaId,
	0),

	(
	(select id from Panel where Name = 'Cannabinoids Flower' and LabId = @labid),
	@thcvaId,
	0
	)

insert into InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias)
values
	(
	@thcvaId,
	(select id from InstrumentType where Name = 'Shimadzu HPLC' and LabId = @labid),
	'THCVA'
	)

insert into AnalyteCoaFormat (AnalyteId, CoaName, CoaOrder, BoldStyle, LabId, SuperScript, Active, deleted)
values
	(
	@thcvaId,
	'Tetrahydrocannabivarinic acid (THCVA)', 45, 0, @labid, ' †', 1, 0
	)

insert into InstrumentTypeAnalyteLoq (AnalyteId, InstrumentTypeId, StateId, ItemTypeId, InstrumentLLoq, InstrumentULoq, Active, deleted)
values
	(
	@thcvaId,
	(select id from InstrumentType where Name = 'Shimadzu HPLC' and LabId = @labid),
	@stateId,
	(select id from ItemType where name = 'Non-Plant' and StateId = @stateid),
	0.25, null, 1, 0
	),

	(
	@thcvaId,
	(select id from InstrumentType where Name = 'Shimadzu HPLC' and LabId = @labid),
	@stateId,
	(select id from ItemType where name = 'Plant' and StateId = @stateid),
	0.5, null, 1, 0
	)
	
--rollback
--commit


