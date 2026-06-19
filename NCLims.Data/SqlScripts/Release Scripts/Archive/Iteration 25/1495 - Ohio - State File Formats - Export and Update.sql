/* This has already been run on Production as a hotfix

declare @stateid int
set @stateid = (select id from state where Abbreviation = 'OH')

select * from TestCategory where stateid = @stateid

begin tran

insert into TestCategory (Active, Deleted, Name, Description, Stateid)
values
(1, 0, 'Voluntary Testing - Terpenes (Plant Material)', '', @stateid),
(1, 0, 'Voluntary Testing - Terpenes (Processed Products)', '', @stateid)

select * from TestCategory where stateid = @stateid

--rollback
--commit

*/


