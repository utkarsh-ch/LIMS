/*  Don't run this script.  The story was recalled during QA.

begin tran

declare @labid int = (select id from lab where slug = 'NCTL')
declare @stateId int = (select stateid from lab where slug = 'NCTL')

update analyte
set name = 'delta9-THCV'
where cas = '28172-17-0' -- THCV becomes delta9-THCV

insert into Analyte (Cas, Name, Computed, LabId, CcCompoundName, Active, deleted)
values
	('28172-17-0+5957-75-5', 'Total THCV', 0,  @labid, '', 1, 0)

declare @totthcvId int = (select id from Analyte where cas = '28172-17-0+5957-75-5')

insert into PanelAnalyte (PanelId, AnalyteId, Computed)
values
	(
	(select id from Panel where Name = 'Cannabinoids PP' and LabId = @labid),
	@totthcvId,
	1),

	(
	(select id from Panel where Name = 'Cannabinoids Flower' and LabId = @labid),
	@totthcvId,
	1
	)

update asf
set asf.analyteid = @totthcvId
from AnalyteStateFileFormat asf
join analyte an on asf.AnalyteId = an.id
where an.cas = '28172-17-0'
and asf.StateId = @stateId

select an.cas, an.name, asf.ReportFileFormat
from AnalyteStateFileFormat asf
join analyte an on asf.AnalyteId = an.id
where an.cas = '28172-17-0+5957-75-5'
and asf.StateId = @stateId


--rollback
--commit
*/


