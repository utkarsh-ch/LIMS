
-- 2178 - Production - Michigan - Mycotoxins Calculations - check scaling
-- Hotfix applied to staging so far.

begin tran

-- Only apply update to Panel for all future Manifest imports.
update p
set p.scalefactor = 1000
--select *
from panel p
join lab l on p.labid = l.id
where p.slug = 'MYCO'
and l.slug = 'NCTLM'

-- Don't fix any individual samples

----update sp
----set sp.scalefactor = 1000
------select s.labsamplenr, *
----from samplepanel sp
----join sample s on sp.sampleid = s.id
----join panel p on sp.panelid = p.id
----join lab l on p.labid = l.id
----where p.slug = 'MYCO'
----and l.slug = 'NCTLM'
----and s.labsamplenr = 57378

--rollback
--commit
