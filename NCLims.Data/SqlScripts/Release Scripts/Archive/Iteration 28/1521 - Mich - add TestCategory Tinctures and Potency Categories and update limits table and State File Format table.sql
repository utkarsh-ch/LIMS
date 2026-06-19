-- Imported state limits on QA for Michigan
-- Imported state file formats on QA for Michigan


/* Already run on Production on 9/1/2022 


begin tran

------------------------------------------------------------ Composite Panels for Michigan New TestCategories ---------------------------------------------
declare @stateid int
set @stateid = (select id from State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from lab where slug = 'NCTLM')

Insert into PotencyCategory(Name, StateId, Active, Deleted) Values('Drink Enhancers', @stateid, 1, 0)
Insert into PotencyCategory(Name, StateId, Active, Deleted) Values('Syrups', @stateid, 1, 0)
Insert into PotencyCategory(Name, StateId, Active, Deleted) Values('Oil-Based Drops', @stateid, 1, 0)
Insert into PotencyCategory(Name, StateId, Active, Deleted) Values('Beverages', @stateid, 1, 0)
Insert into PotencyCategory(Name, StateId, Active, Deleted) Values('Tinctures', @stateid, 1, 0)

Insert into TestCategory(Name, StateId, Active, Deleted) Values('Tinctures', @stateid, 1, 0)

select * from Panel
--begin tran
insert into panel 
( active, deleted, name, slug, labid, scalefactor, significantdigits, paneltype, panelgroupname, qualitativefirst, requiresmoisturecontent, decimalformattype,
TestCategoryId)
values 
(1, 0, 'Tinctures', 'TINC', @labid, 0, 0, 0, '', 0, 0, 1, (select id from testcategory where name = 'Tinctures' and StateId = @stateid))

select * from Panel


select * from PanelPanel
insert into panelpanel (parentpanelid, childpanelid)
values

--'Tinctures', 'TINCTURE'
((select id from panel where slug = 'TINC' and labid = @labid),(select id from panel where slug = 'POT' and labid = @labid and name = 'Cannabinoids PP')),
((select id from panel where slug = 'TINC' and labid = @labid),(select id from panel where slug = 'CRA' and labid = @labid)),
((select id from panel where slug = 'TINC' and labid = @labid),(select id from panel where slug = 'RSA' and labid = @labid)),
((select id from panel where slug = 'TINC' and labid = @labid),(select id from panel where slug = 'FM' and labid = @labid)),
((select id from panel where slug = 'TINC' and labid = @labid),(select id from panel where slug = 'MICRO' and labid = @labid)),
((select id from panel where slug = 'TINC' and labid = @labid),(select id from panel where slug = 'WA' and labid = @labid))

select * from PanelPanel

--commit
*/
