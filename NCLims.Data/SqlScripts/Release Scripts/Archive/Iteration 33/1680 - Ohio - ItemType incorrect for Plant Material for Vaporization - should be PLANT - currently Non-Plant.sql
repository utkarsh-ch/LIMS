begin tran

select ic.name as ItemCategory, it.Name as ItemType, s.Abbreviation
from itemCategory ic
join itemType it on ic.ItemTypeId = it.id
join state s on it.stateid = s.id
where s.Abbreviation = 'OH'
and ic.name = 'Plant Material for Vaporization'
order by ic.name

-- Change ItemType for this ItemCategory to Plant
update ic
set ic.ItemtypeId = (select id 
                     from ItemType
					 where stateid = s.id
					 and name = 'Plant')
from itemCategory ic
join itemType it on ic.ItemTypeId = it.id
join state s on it.stateid = s.id
where s.Abbreviation = 'OH'
and ic.name = 'Plant Material for Vaporization'

select ic.name as ItemCategory, it.Name as ItemType, s.Abbreviation
from itemCategory ic
join itemType it on ic.ItemTypeId = it.id
join state s on it.stateid = s.id
where s.Abbreviation = 'OH'
and ic.name = 'Plant Material for Vaporization'
order by ic.name

--rollback
--commit


