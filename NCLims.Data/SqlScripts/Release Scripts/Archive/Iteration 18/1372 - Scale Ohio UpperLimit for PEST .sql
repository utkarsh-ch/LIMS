
-------------- Scale upper limit for OH PEST by 1/1000 -----------------------

select an.name, p.slug, al.UpperLimit
from analytelimit al
join analyte an on al.AnalyteId = an.id
join panelanalyte pa on an.id = pa.AnalyteId
join panel p on pa.PanelId = p.id
join lab l on p.LabId = l.id
where l.slug = 'NCTL'
and p.slug = 'PEST'
and al.StateId = (select id from State where Abbreviation = 'OH')
order by p.slug, an.name -- expect 22 rows

begin tran
update al
set upperlimit = upperlimit/1000
--select l.Name, an.name, al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
join panelanalyte pa on an.id = pa.AnalyteId
join panel p on pa.PanelId = p.id
join lab l on p.LabId = l.id
where l.slug = 'NCTL'
and p.slug = 'PEST'
and al.StateId = (select id from State where Abbreviation = 'OH')-- 22 rows affected.

select an.name, p.slug, al.UpperLimit
from analytelimit al
join analyte an on al.AnalyteId = an.id
join panelanalyte pa on an.id = pa.AnalyteId
join panel p on pa.PanelId = p.id
join lab l on p.LabId = l.id
where l.slug = 'NCTL'
and p.slug = 'PEST'
and al.StateId = (select id from State where Abbreviation = 'OH')
order by p.slug, an.name -- expect 22 rows.

--commit
--rollback






