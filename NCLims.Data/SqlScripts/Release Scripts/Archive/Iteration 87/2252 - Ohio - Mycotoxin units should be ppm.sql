
-- Ohio - Mycotoxins - apply consistent standards for units of measure and displayed data across multiple UIs and on Certificates of Analysis (COAs)

begin tran

--commit
--rollback

select p.units, p.limitunits
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTL'
and p.Slug = 'MYCO'

update p
set p.units = 'ppm', p.limitunits = 'ppm'
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTL'
and p.Slug = 'MYCO'

select p.units, p.limitunits
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTL'
and p.Slug = 'MYCO'

/*  Don't run this part on production.  It's just for QA

select sp.units
from samplepanel sp
join panel p on sp.panelid = p.id
join sample s on sp.sampleid = s.id
join lab l on p.labid = l.id
where l.slug = 'NCTL'
and p.Slug = 'MYCO'
and s.LabSampleNr = 147924

update sp
set sp.units = 'ppm'
from samplepanel sp
join panel p on sp.panelid = p.id
join sample s on sp.sampleid = s.id
join lab l on p.labid = l.id
where l.slug = 'NCTL'
and p.Slug = 'MYCO'
and s.LabSampleNr = 147924

select sp.units
from samplepanel sp
join panel p on sp.panelid = p.id
join sample s on sp.sampleid = s.id
join lab l on p.labid = l.id
where l.slug = 'NCTL'
and p.Slug = 'MYCO'
and s.LabSampleNr = 147924

*/