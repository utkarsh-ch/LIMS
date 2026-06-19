-- Already executed on prod, staging, qa environments
begin tran
declare @testcategoryid as int = (select Id from TestCategory where  Name='Additional Tests')
declare @labid as int = (select id  from Lab where Slug='NCTLM')

update NeededBy
set NeededByDow ='Tuesday'
where TestCategoryId=@testcategoryid and MicroSelected=0 and LabId=@labid
and ReceivedDow in ('Friday','Saturday','Sunday')

-- rollback
-- commit
