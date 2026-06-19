delete from samplepanelanalyte
delete from samplepanel
delete from sample
delete from manifest

declare @clientid int
select @clientid = (select top 1 id from client where name like'Dudley%')

------------------- Manifests -----------------------------------------------

insert into manifest (MetrcManifestId, receivedon, neededby, clientId, active, deleted, createdon, modifiedon)
values ('000004567', getdate(), dateadd(week, 1, getdate()), @clientId, 1, 0, getutcdate(), getutcdate())

declare @manifestId1 int
set @manifestid1 = SCOPE_IDENTITY()

insert into manifest (MetrcManifestId, receivedon, neededby, clientId, active, deleted, createdon, modifiedon)
values ('000002256', getdate(), dateadd(week, 1, getdate()), @clientId, 1, 0, getutcdate(), getutcdate())

declare @manifestId2 int
set @manifestid2 = SCOPE_IDENTITY()

------------------------------------------------------------------------

------------------------ Samples --------------------------------------------------------------
-------- Manifest 1
insert into sample (sourcePackageNr, metrcPackageNr, sampleNr, manifestid, strainid, itembrandid, location, neededby, active, deleted, createdon, modifiedon)
values
(
'1A4070100000385000004238',
'1A4070100000385000001122',
'000004567-1',
@manifestId1, 
  (select id from itembrand order by id offset 1 rows fetch next 1 rows only),
(select id from strain order by id offset 1 rows fetch next 1 rows only),
  0,
  dateadd(week, 1, getdate()),
  1,
  0,
  getutcdate(),
  getutcdate()
  )

  declare @flowersampleid int
  select @flowersampleid = SCOPE_IDENTITY()


insert into sample (sourcePackageNr, metrcPackageNr, sampleNr, manifestid, strainid, itembrandid, location, neededby, active, deleted, createdon, modifiedon)
values
(
'1A4070100000385000004239',
'1A4070100000385000001144',
'000004567-2',
@manifestId1, 
(select top 1 id from strain),
(select top 1 id from itembrand),
  0,
  dateadd(week, 1, getdate()),
  1,
  0,
  getutcdate(),
  getutcdate()
  )

  declare @nonflowersampleid int
  select @nonflowersampleid = SCOPE_IDENTITY()

  ----- Manifest 2

  insert into sample (sourcePackageNr, metrcPackageNr, sampleNr, manifestid, strainid, itembrandid, location, neededby, active, deleted, createdon, modifiedon)
values
(
'1A4070100000385000006655',
'1A4070100000385000001188',
  '000002256-1',
@manifestId2, 
  (select id from itembrand order by id offset 1 rows fetch next 1 rows only),
(select id from strain order by id offset 1 rows fetch next 1 rows only),
0,
dateadd(week, 1, getdate()),
  1,
  0,
  getutcdate(),
  getutcdate()
  )


insert into sample (sourcePackageNr, metrcPackageNr, sampleNr, manifestid, strainid, itembrandid, location, neededby, active, deleted, createdon, modifiedon)
values
(
'1A4070100000385000006655',
'1A4070100000385000001199',
'000002256-2',
@manifestId2, 
(select top 1 id from strain),
(select top 1 id from itembrand),
  0,
  dateadd(week, 1, getdate()),
  1,
  0,
  getutcdate(),
  getutcdate()
  )

------------------------------------------------------------------------------------------------------
 


  -------------- Cannabinoid samplePanel and samplePanelAnalyte ------------------------------------------

insert into samplepanel (sampleid, panelid, createdon, modifiedon, active, deleted)
values
(@flowersampleid, 
(select id from panel p
 where p.name = 'Cannabinoids'),
 GETUTCDATE(),
 getutcdate(),
 1,
 0)

 declare @samplepanelid int
 select @samplepanelid = SCOPE_IDENTITY()

 insert into samplepanelanalyte (samplepanelid, analyteid, Processed, Active, Deleted, createdon, modifiedon)
 select @samplepanelid, an.id, 0, 1, 0, getutcdate(), getutcdate()
 from analyte an
 join paneltype pt on an.paneltypeid = pt.id
 where pt.name = 'Cannabinoids'


insert into samplepanel (sampleid, panelid, createdon, modifiedon, active, deleted)
values
(@flowersampleid, 
(select id from panel p
 where p.name = 'Pesticides'),
 GETUTCDATE(),
 getutcdate(),
 1,
 0)


 select @samplepanelid = SCOPE_IDENTITY()

 insert into samplepanelanalyte (samplepanelid, analyteid, Processed, Active, Deleted, createdon, modifiedon)
 select @samplepanelid, an.id, 0, 1, 0, getutcdate(), getutcdate()
 from analyte an
 join paneltype pt on an.paneltypeid = pt.id
 where pt.name = 'Pesticides'

 --------------------------------- end sample 28955 ---------------------------------------------------



 update samplepanel
 set notes = 'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.'
 