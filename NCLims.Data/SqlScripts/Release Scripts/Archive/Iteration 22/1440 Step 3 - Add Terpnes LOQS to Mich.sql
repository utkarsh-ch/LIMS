------------------------------ InstrumentLoq -----------------------------------
/*
 *  Run this on the night before new files with expanded terpenes for Ohio wil be run.
 */
declare @labid int
set @labid = (select id from [AZLIMSQA].NCLimsQA.dbo.lab where slug = 'NCTLM')

declare @stateid int
set @stateid = (select s.id 
					from [AZLIMSQA].NCLimsQA.dbo.state s
					join [AZLIMSQA].NCLimsQA.dbo.lab l on s.id = l.stateid
					where l.id = @labid)

declare @stateAbbrev nvarchar(20)
set @stateAbbrev = (select abbreviation from [AZLIMSQA].NCLimsQA.dbo.state where id = @stateId)

declare @terpenesPanelId int
set @terpenesPanelId = (select id from [AZLIMSQA].NCLimsQA.dbo.panel
						where slug = 'TERPS'
						and labid = @labid)

						declare @instrumenttypeid int
set @instrumenttypeid = (select instrumenttypeid 
						from [AZLIMSQA].NCLimsQA.dbo.Panel 
						where id = @terpenesPanelId)

delete iloq
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on iloq.AnalyteId = an.id
join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on an.cas = xterps.cas
where iloq.InstrumentTypeId = @instrumenttypeid

insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq (active, deleted, analyteid, InstrumentTypeId, Loq, stateid)
select 1, 0, an.id, @instrumenttypeid, xterps.Iloq, @stateid
from [AZXIMPORT].Ximport.dbo.xTerpenes xterps
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on xterps.cas = an.cas
where charindex(@stateAbbrev, xterps.states) > 0

select 'Instrumentloqs for Terpenes (62) for ', @stateAbbrev, count(1)
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on iloq.AnalyteId = an.id
join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on xterps.cas = an.cas
where iloq.InstrumentTypeId = @instrumentTypeId

select an.cas, an.name, iloq.loq
from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq iloq
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on iloq.AnalyteId = an.id
--join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on xterps.cas = an.cas
where iloq.InstrumentTypeId = @instrumentTypeId
order by an.name






