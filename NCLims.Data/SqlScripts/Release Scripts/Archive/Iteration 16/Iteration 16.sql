---------------------------------------Iteration 15 scripts -------------------------------------

begin transaction;

declare @labid int
set @labid = (select id from lab where slug = 'NCTLM')

select *
from panel p
where labid = @labid
and slug = 'MICRO'

update p
set p.AllowPartialAnalytes = 1
from panel p
where labid = @labid
and slug = 'MICRO'

select *
from panel p
where labid = @labid
and slug = 'MICRO'



-- Script to set Admin role for those who will administer users.

insert into AspNetRoles (name, NormalizedName, ConcurrencyStamp)
values ('Admin', 'ADMIN', newid())

insert into AspNetUserRoles (UserId, RoleId)
values
(
(select id from aspnetusers where username = 'ascavone@nctl.com'),
(select id from aspnetroles where Name = 'Admin')
),
(
(select id from aspnetusers where username = 'ascavonem@nctl.com'),
(select id from aspnetroles where Name = 'Admin')
),
(
(select id from aspnetusers where username = 'tlasky@nctl.com'),
(select id from aspnetroles where Name = 'Admin')
),
(
(select id from aspnetusers where username = 'Msellm@nctl.com'),
(select id from aspnetroles where Name = 'Admin')
),
(
(select id from aspnetusers where username = 'Msell@nctl.com'),
(select id from aspnetroles where Name = 'Admin')
),
(
(select id from aspnetusers where username = 'csnyder@nctl.com'),
(select id from aspnetroles where Name = 'Admin')
)


update aspnetusers set active = 1

go
--------------------------------------------------------------------------------------

---------------------- Add empty row to Ohio Testcatgories. --------------------------------

declare @stateid int
set @stateid = (select id from state where Abbreviation = 'OH')

insert into testcategory (Active, deleted, name, description, stateid)
values (1, 0, '<null>', 'Produces empty row in testcategory selector for Ohio.', @stateid)

---------------------------------------------------------------------------------------

select * from testcategory

-------------------------------- Fix computed flag for ohio TOTTHC+  ----------------------------------
declare @labid int
set @labid = (select id from lab where slug = 'NCTL')

update pa
set computed = 1
from panelanalyte pa
join panel p on pa.panelid = p.id
join analyte an on pa.analyteid = an.id
where p.labid = @labid
and an.cas = 'TOTTHC+'

select an.cas, an.name, pa.computed, pa.*
from panelanalyte pa
join panel p on pa.panelid = p.id
join analyte an on pa.analyteid = an.id
where p.labid = @labid
and an.cas = 'TOTTHC+'

update spa
set spa.computed = 1
from samplepanelanalyte spa
join samplepanel sp on spa.SamplePanelId = sp.id
join panel p on sp.panelid = p.id
join analyte an on spa.analyteid = an.id
where p.labid = @labid
and an.cas in ('1402-68-2', '1330-20-7', 'TOTCBD', 'TOTTHC', 'TOTTHC+')
and spa.computed = 0

select an.name, spa.computed, spa.*
from samplepanelanalyte spa
join samplepanel sp on spa.SamplePanelId = sp.id
join panel p on sp.panelid = p.id
join analyte an on spa.analyteid = an.id
where p.labid = @labid
and an.cas in ('1402-68-2', '1330-20-7', 'TOTCBD', 'TOTTHC', 'TOTTHC+')
and spa.computed = 0

----------------------------------------------------------------------------------------------------

--commit;
--rollback;