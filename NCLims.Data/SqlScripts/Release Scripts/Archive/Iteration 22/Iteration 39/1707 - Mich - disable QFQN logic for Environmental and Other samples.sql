begin tran
declare @stateId int = (select id from state where abbreviation = 'MI')

update ItemCategory
set SuppressQfQn = 0

update ItemCategory
set SuppressQfQn = 1
where stateid = @stateid
and (name = 'Other' or name = 'Environmental')

-- rollback
-- commit
