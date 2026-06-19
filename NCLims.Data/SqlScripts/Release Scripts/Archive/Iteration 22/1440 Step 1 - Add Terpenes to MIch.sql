
/*
 * Run this on the night before the new manifests with expanded Terpenes for Ohio will be imported
*/
--- ********************** Run this once for 'NCTLM'  *********************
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


------------------- Validation -------------------------------------

update [AZXIMPORT].Ximport.dbo.xTerpenes
set cas = Trim(cas), analyte = trim(analyte)

select 'Invalid states', States
from [AZXIMPORT].Ximport.dbo.xTerpenes
where States not in ('MI', 'OH', 'MI, OH')


------------------------------------ Analytes --------------------------------------

-- Fix CAS for existing isoborneol
update [AZLIMSQA].NCLimsQA.dbo.Analyte
set cas = '124-76-5'
where cas = '464-45-9'

-- Fix CAS for existing Fenchone
update [AZLIMSQA].NCLimsQA.dbo.Analyte
set cas = '7787-20-4'
where cas = '1195-79-5'

-- Fix CAS for existing alpha-Terpineol
update [AZLIMSQA].NCLimsQA.dbo.Analyte
set cas = '98-55-5'
where cas = '8000-41-7'

select 'Source Terpenes Analytes (63) for', @stateAbbrev, count(1)
from [AZXIMPORT].Ximport.dbo.xTerpenes xterps
where charindex(@stateAbbrev, xterps.states) > 0

insert into [AZLIMSQA].NCLimsQA.dbo.Analyte (active, deleted, cas, name, computed)
select 1, 0, xterp.cas, xterp.instrumentalias, 0
from [AZXIMPORT].Ximport.dbo.xTerpenes xterp
where xterp.cas not in (select cas from [AZLIMSQA].NCLimsQA.dbo.Analyte)



----------------------- Panel Analytes ------------------------------------
delete pa
from [AZLIMSQA].NCLimsQA.dbo.panelanalyte pa
where pa.panelid = @terpenesPanelId


insert into [AZLIMSQA].NCLimsQA.dbo.panelanalyte (PanelId, AnalyteId, Computed)
select @terpenesPanelId, an.id, xterps.computed
from [AZXIMPORT].Ximport.dbo.xTerpenes xterps
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on xterps.cas = an.cas
where charindex(@stateAbbrev, xterps.states) > 0

select 'Terpene panel analytes (63) for ', @stateAbbrev, count(1)
from [AZLIMSQA].NCLimsQA.dbo.panelanalyte pa
where pa.panelid = @terpenesPanelId

--------------------- CoAFormats ---------------------------------

insert into [AZLIMSQA].NCLimsQA.dbo.AnalyteCoAFormat 
(active, deleted, analyteid, coaName, coaOrder, BoldStyle, labId)
select 1, 0, an.id, xterps.instrumentalias, 0, 0, @labId
from [AZXIMPORT].Ximport.dbo.xTerpenes xterps
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on xterps.cas = an.cas
where charindex(@stateAbbrev, xterps.states) > 0
and an.id not in (select analyteid from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoAFormat
							where labid = @labid)
and xterps.Constituent = 0

--select 'Coa Formats for Terpenes (51) for ', @stateAbbrev, count(1)
--from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoAFormat acoa
--join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on acoa.analyteid = xterps.analyteid
--where acoa.labid = @labid

-------------------------------  InstrumentTypeAnalytes ----------------------------------------

declare @instrumenttypeid int
set @instrumenttypeid = (select instrumenttypeid 
						from [AZLIMSQA].NCLimsQA.dbo.Panel 
						where id = @terpenesPanelId)


insert into [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte (analyteid, InstrumentTypeId, analytealias)
select an.id, @instrumenttypeid, xterps.InstrumentAlias
from [AZXIMPORT].Ximport.dbo.xTerpenes xterps
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on xterps.cas = an.cas
where charindex(@stateAbbrev, xterps.states) > 0
and xterps.Computed = 0
and xterps.instrumentalias not in (select analytealias from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte
									where InstrumentTypeId = @instrumenttypeid)


--select 'InstrumentTypeAnalytes for Terpenes (59) for ', @stateAbbrev, count(1)
--from [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyte ita
--join [AZXIMPORT].Ximport.dbo.xTerpenes xterps on ita.analyteid = xterps.analyteid
--where ita.InstrumentTypeId = @instrumentTypeId

