-- 2281 - Ohio - Production - Add Item Category Hemp-Derived Ingredient- External Source

/* run as hotfix to staging and production on 12/24/2024
begin tran

--commit
--rollback

declare @stateId int = (select id from State where Abbreviation = 'OH')

insert into ItemCategory (Name, Description, ItemTypeId, StateId, CreatedOn, ModifiedOn, Active, deleted)
values
(
'Hemp-Derived Ingredient- External Source',
'Hemp-Derived Ingredient- External Source',
(select id from ItemType where Name = 'Non-Plant' and StateId = @stateId),
@stateId,
getutcdate(),
getutcdate(),
1,
0
)

select it.Name, ic.Name 
from ItemCategory ic
join ItemType it on ic.ItemTypeId = it.Id
where it.StateId = @stateId

*/


