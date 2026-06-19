/****** Script for SelectTopNRows command from SSMS  ******/


  insert into client
  (name, ContactFirstName, ContactLastName, Address1, Address2, city, PostalCode, Email, license, stateid, labid, clienttypeid, active, deleted, createdon, modifiedon)
  values
 -- ('Ancient Roots', 'Stephanie','Piantanida','2420 S. US Highway 68',null,'Wilmington','45177','spiantanida@ancientrootsohio.com', 'MMCPC00014', 2, 1001, 3, 1, 0, getutcdate(), getutcdate())
 ('PharmaCann Ohio', 'Cardinas', 'Campbell', '4020 Hunts Landing Rd.', null, 'Buckeye Lake', '43008', 'cardinas.campbell@pharmacann.com', 'MMCPP00048', 2, 1001, 3, 1, 0,  getutcdate(), getutcdate())

  SELECT *
  FROM [dbo].[Client]
  where name like '%PharmaCann%'
  or name like '%Ancient%'
  order by name
