/****** Script for SelectTopNRows command from SSMS  ******/
insert into client
([Active],[Deleted],[Name],[ContactFirstName],[ContactLastName],[Address1],[Address2],[City],[PostalCode],[Phone],[Email],[Level],[License],[StateId],[LabId],[ClientTypeId],[CreatedOn],[ModifiedOn],[CcClientId])
values
(1, 0, 'Klutch Cannabis', '', '', '', '', '', '44302', '', '', 1, 'MMCPC00019', 2, 1001, 2, getutcdate(), getutcdate(), ''),
(1, 0, 'Klutch Cannabis', '', '', '', '', '', '44302', '', '', 1, 'MMCPP00017', 2, 1001, 3, getutcdate(), getutcdate(), ''),

(1, 0, 'Pure OH LLC', 'Curtis', 'Veiock', '101 Kemple Dr.', '', 'East Palestine', '44413', '', 'curtis@whtlbl.com', 1, 'MMCPC00085', 2, 1001, 2, getutcdate(), getutcdate(), ''),
(1, 0, 'Pure OH LLC', 'Curtis', 'Veiock', '102 Kemple Dr.', '', 'East Palestine', '44413', '', 'curtis@whtlbl.com', 1, 'MMCPP00045', 2, 1001, 3, getutcdate(), getutcdate(), ''),
(1, 0, 'Pure Ohio Wellness', 'Larry', 'Pegram', '4020 Dayton Springfield Rd.', '', 'Springfield', '45502', '', 'nick@pureohiowellness.com', 1, 'MMCPP00036', 2, 1001, 3, getutcdate(), getutcdate(), ''),
(1, 0, 'Main Street Health', 'David', 'Fleck', '2137 S. Main St.', '', 'Morton', '61550', '', 'dfleck@mainstreethealthoh.com', 1, 'MMCPP00044', 2, 1001, 3, getutcdate(), getutcdate(), '')

update client
set phone = null
where phone = ''