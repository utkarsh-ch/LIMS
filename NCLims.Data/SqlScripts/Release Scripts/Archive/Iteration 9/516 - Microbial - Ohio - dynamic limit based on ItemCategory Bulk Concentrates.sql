--select *
--from itemcategory ic
--where ic.name = 'Bulk Concentrate'

insert into analytelimit (upperlimit, analyteid, itemcategoryid, stateid, createdon, modifiedon, active, deleted)
select 10000, an.id, 
(select id from itemcategory where name = 'Bulk Concentrate'),
s.id, getutcdate(), getutcdate(), 1, 0
from analytelimit al
left join analyte an on al.AnalyteId = an.id
left join state s on al.stateid = s.id
where 1 = 1
and an.cas = 'TABAC'
and s.Abbreviation = 'OH'

insert into analytelimit (upperlimit, analyteid, itemcategoryid, stateid, createdon, modifiedon, active, deleted)
select 1000, an.id, 
(select id from itemcategory where name = 'Bulk Concentrate'),
s.id, getutcdate(), getutcdate(), 1, 0
from analytelimit al
left join analyte an on al.AnalyteId = an.id
left join state s on al.stateid = s.id
where 1 = 1
and an.cas = 'TYAM'
and s.Abbreviation = 'OH'

insert into analytelimit (upperlimit, analyteid, itemcategoryid, stateid, createdon, modifiedon, active, deleted)
select 100, an.id, 
(select id from itemcategory where name = 'Bulk Concentrate'),
s.id, getutcdate(), getutcdate(), 1, 0
from analytelimit al
left join analyte an on al.AnalyteId = an.id
left join state s on al.stateid = s.id
where 1 = 1
and an.cas = 'TOTCOLI'
and s.Abbreviation = 'OH'

insert into analytelimit (upperlimit, analyteid, itemcategoryid, stateid, createdon, modifiedon, active, deleted)
select 100, an.id, 
(select id from itemcategory where name = 'Bulk Concentrate'),
s.id, getutcdate(), getutcdate(), 1, 0
from analytelimit al
left join analyte an on al.AnalyteId = an.id
left join state s on al.stateid = s.id
where 1 = 1
and an.cas = 'BTGN'
and s.Abbreviation = 'OH'


select an.id, an.cas, an.name, al.* 
from analytelimit al
left join analyte an on al.AnalyteId = an.id
left join state s on al.stateid = s.id
where 1 = 1
and an.cas in ('TABAC', 'BTGN', 'TOTCOLI', 'TYAM')
and s.Abbreviation = 'OH'



