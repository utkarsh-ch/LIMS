/*  This script was run as an Iteration 20 hotfix to production. 
 * Dont run it again during a release.


declare @stateId int
set @stateId = (select id from state where abbreviation = 'OH')

select * from itemcategory ic
join state s on ic.stateid = s.id
where s.abbreviation = 'OH'

begin tran

insert into itemcategory (Active, deleted, Name, Description, ItemTypeId, StateId)
values
(1, 0, 'Kief', '', 
(select id from itemtype where name = 'Non-Plant' and stateid = @stateid), @stateid),
(1, 0, 'Plant Material for Vaporization', '', 
(select id from itemtype where name = 'Non-Plant' and stateid = @stateid), @stateid),
(1, 0, 'Sublingual for Oral Administration', '', 
(select id from itemtype where name = 'Non-Plant' and stateid = @stateid), @stateid)

select * from itemcategory ic
join state s on ic.stateid = s.id
where s.abbreviation = 'OH'

--rollback
--commit
*/