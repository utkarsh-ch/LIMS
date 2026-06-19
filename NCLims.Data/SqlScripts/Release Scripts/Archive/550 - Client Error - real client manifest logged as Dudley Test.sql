/****** Script for SelectTopNRows command from SSMS  ******/
SELECT ct.name, c.* from client c
join clienttype ct on c.ClientTypeId = ct.id
where c.name like '%Standard Wellness%'

SELECT ct.name, c.* from client c
join clienttype ct on c.ClientTypeId = ct.id
where c.name like '%Dudley%'
  
select * from manifest
where clientid = 24

update manifest
set clientid = 39
where id = 312

delete from client
where id = 24


