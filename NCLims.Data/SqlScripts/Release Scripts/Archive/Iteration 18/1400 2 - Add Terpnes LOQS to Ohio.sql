------------------------------ InstrumentLoq -----------------------------------
/*
 *  Run this on the night before new files with expanded terpenes for Ohio wil be run.
 */
declare @labid int
set @labid = (select id from [AZLIMSSTAGING].NCLimsStaging.dbo.lab where slug = 'NCTL')

declare @stateid int
set @stateid = (select s.id 
					from [AZLIMSSTAGING].NCLimsStaging.dbo.state s
					join [AZLIMSSTAGING].NCLimsStaging.dbo.lab l on s.id = l.stateid
					where l.id = @labid)

declare @stateAbbrev nvarchar(20)
set @stateAbbrev = (select abbreviation from [AZLIMSSTAGING].NCLimsStaging.dbo.state where id = @stateId)

declare @terpenesPanelId int
set @terpenesPanelId = (select id from [AZLIMSSTAGING].NCLimsStaging.dbo.panel
						where slug = 'TERPS'
						and labid = @labid)

						declare @instrumenttypeid int
set @instrumenttypeid = (select instrumenttypeid 
						from [AZLIMSSTAGING].NCLimsStaging.dbo.Panel 
						where id = @terpenesPanelId)

delete iloq
from [AZLIMSSTAGING].NCLimsStaging.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSSTAGING].NCLimsStaging.dbo.Analyte an on iloq.AnalyteId = an.id
join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on an.cas = xterps.cas
where iloq.InstrumentTypeId = @instrumenttypeid

insert into [AZLIMSSTAGING].NCLimsStaging.dbo.InstrumentTypeAnalyteLoq (active, deleted, analyteid, InstrumentTypeId, Loq, stateid)
select 1, 0, an.id, @instrumenttypeid, xterps.Iloq, @stateid
from [AZXIMPORT].Ximport.dbo.xTerpenes xterps
join [AZLIMSSTAGING].NCLimsStaging.dbo.Analyte an on xterps.cas = an.cas
where charindex(@stateAbbrev, xterps.states) > 0

select 'Instrumentloqs for Terpenes (62) for ', @stateAbbrev, count(1)
from [AZLIMSSTAGING].NCLimsStaging.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSSTAGING].NCLimsStaging.dbo.Analyte an on iloq.AnalyteId = an.id
join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on xterps.cas = an.cas
where iloq.InstrumentTypeId = @instrumentTypeId

select an.cas, an.name, iloq.loq
from [AZLIMSSTAGING].NCLimsStaging.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSSTAGING].NCLimsStaging.dbo.Analyte an on iloq.AnalyteId = an.id
--join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on xterps.cas = an.cas
where iloq.InstrumentTypeId = @instrumentTypeId
order by an.name






