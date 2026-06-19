/* ******************** Script already run as hotfix on QA, Staging, and Production  

select ic.Name
from itemcategory ic
join itemtype it on ic.itemtypeid = it.id
join state s on it.stateid = s.id
where s.Abbreviation = 'OH'


begin tran

update ic
set name = 'Bulk Kief'
from itemcategory ic
join itemtype it on ic.itemtypeid = it.id
join state s on it.stateid = s.id
where s.Abbreviation = 'OH'
and ic.name = 'Kief'

select ic.Name
from itemcategory ic
join itemtype it on ic.itemtypeid = it.id
join state s on it.stateid = s.id
where s.Abbreviation = 'OH'



--Rollback
--Commit

*/

