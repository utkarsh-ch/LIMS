------------------------------------- Import Limits from XImports DB ---------------------------

-- NOTE:   Do this for MI and OH  - Two places 

select 'instrument type is not in target', instrumenttype, analyte
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq xloq
where (instrumenttype COLLATE SQL_Latin1_General_CP1_CS_AS) not in 
       (select it.name 
	   from [AZLIMSQA].NCLimsQA.dbo.InstrumentType it
	   join [AZLIMSQA].NCLimsQA.dbo.Lab l on xloq.Lab = l.slug
	   where labid = l.id)
and trim(instrumenttype) is not null
and instrumenttype <> ''

select 'itemtype is not in target', itemtype
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq xloq
where (itemtype COLLATE SQL_Latin1_General_CP1_CS_AS) not in 
		(select it.name 
		from [AZLIMSQA].NCLimsQA.dbo.ItemType it
	    join [AZLIMSQA].NCLimsQA.dbo.Lab l on xloq.Lab = l.slug
		where it.stateid = l.stateid)
and trim(itemtype) is not null
and itemtype <> ''


select 'Lab is invalid', Lab
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq
where lab not in ('NCTL', 'NCTLM')

go

-------------------------------------------------------
-- copy xIntrumentTypeAnalyteLoq to target Lims DB----
-------------------------------------------------------

-- delete old instrument loqs
delete 
from  [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq

-- import instrument loqs from Ximport
insert into  [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq
(active, deleted, analyteid, ItemTypeId, InstrumentTypeId, stateid, InstrumentLLoq, InstrumentULoq)
select 1, 0, an.id, it.id, ints.Id, l.stateid,
xal.lloq, xal.uloq
--select an.cas, xal.analyte
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq xal
left join [AZLIMSQA].NCLimsQA.dbo.Lab l on xal.Lab = l.Slug
left join  [AZLIMSQA].NCLimsQA.dbo.analyte an on xal.cas = an.cas
left join  [AZLIMSQA].NCLimsQA.dbo.itemtype it on xal.itemtype = it.name and it.stateid = l.stateid
left join  [AZLIMSQA].NCLimsQA.dbo.instrumenttype ints on xal.instrumenttype = ints.name and ints.labid = l.id
where xal.cas <> 'Bogus'



select count(1)
from [AZXIMPORT].ximport.dbo.xInstrumentTypeLoq


select count(1)
from  [AZLIMSQA].NCLimsQA.dbo.InstrumentTypeAnalyteLoq

