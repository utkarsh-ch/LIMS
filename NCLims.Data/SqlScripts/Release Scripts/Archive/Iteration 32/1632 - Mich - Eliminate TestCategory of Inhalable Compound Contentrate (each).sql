-- Script was already run on production as a hotfix  ----------
/*
begin tran

select *
from testcategory tc
join state s on tc.stateid = s.id
where s.abbreviation = 'MI'
order by tc.name

update tc
set Active = 0, deleted = 1
from testcategory tc
join state s on tc.stateid = s.id
where s.abbreviation = 'MI'
and tc.name = 'Inhalable Compound Concentrate (each)'


select *
from testcategory tc
join state s on tc.stateid = s.id
where s.abbreviation = 'MI'
order by tc.name

select *
from samplepanel sp
join testcategory tc on sp.testcategoryid = tc.id
join state s on tc.stateid = s.id
where tc.name = 'Inhalable Compound Concentrate (each)'
and s.abbreviation = 'MI'


--select *
update sp
set sp.testcategoryid = (select tc.id 
                         from testcategory tc
						 join state s on tc.stateid = s.id
						 where s.abbreviation = 'MI'
						 and tc.Name = 'Inhalable Compound Concentrate')
from samplepanel sp
join testcategory tc on sp.testcategoryid = tc.id
join state s on tc.stateid = s.id
where tc.name = 'Inhalable Compound Concentrate (each)'
and s.abbreviation = 'MI'

select *
from samplepanel sp
join testcategory tc on sp.testcategoryid = tc.id
join state s on tc.stateid = s.id
where tc.name = 'Inhalable Compound Concentrate (each)'
and s.abbreviation = 'MI'


--commit
--rollback
*/

