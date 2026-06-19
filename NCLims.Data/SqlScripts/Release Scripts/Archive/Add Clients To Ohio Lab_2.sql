/****** Script for SelectTopNRows command from SSMS  ******/
insert into client
([Active],[Deleted],[Name],[ContactFirstName],[ContactLastName],[Address1],[Address2],[City],[PostalCode],[Phone],[Email],[Level],[License],[StateId],[LabId],[ClientTypeId],[CreatedOn],[ModifiedOn],[CcClientId])
values


(1, 0, 'Certified Cultivators', 'Scott', 'Miller', '1654 Springfield St.', '', 'Dayton', '45403', '', 'scott@certifiedcultivators.com', 1, 'MMCPP00034', 2, 1001, 2, getutcdate(), getutcdate(), ''),
(1, 0, 'Certified Cultivators', 'Scott', 'Miller', '1654 Springfield St.', '', 'Dayton', '45403', '', 'scott@certifiedcultivators.com', 1, 'MMCPC00091', 2, 1001, 3, getutcdate(), getutcdate(), ''),

(1, 0, 'Curaleaf', 'Michelle', 'Blank', '150 Commerce Blvd.', '', 'Johnstown', '43031', '', 'mblank@curaleaf.com', 1, 'MMCPC00127', 2, 1001, 2, getutcdate(), getutcdate(), ''),
(1, 0, 'Curaleaf', 'Michelle', 'Blank', '150 Commerce Blvd.', '', 'Johnstown', '43031', '', 'mblank@curaleaf.com', 1, 'MMCPP00103', 2, 1001, 3, getutcdate(), getutcdate(), ''),
(1, 0, 'Diamond Science, LLC', 'Aaron', 'Morgan', '2046 Valley Street', '', 'Dayton', '45404', '', 'aaron@ohiocleanleaf.com', 1, 'MMCPP00049', 2, 1001, 3, getutcdate(), getutcdate(), ''),

(1, 0, 'Firelands Scientific', 'Greg', 'Cozzens', '2300 University Drive E', '', 'Huron', '44839', '', 'greg.cozzens@ohpatientschoice.com', 1, 'MMCPC00023', 2, 1001, 2, getutcdate(), getutcdate(), ''),
(1, 0, 'Firelands Scientific', 'Greg', 'Cozzens', '2300 University Drive E', '', 'Huron', '44839', '', 'greg.cozzens@ohpatientschoice.com', 1, 'MMCPP00067', 2, 1001, 3, getutcdate(), getutcdate(), ''),

(1, 0, 'Ohio Green Grow dba Grassroots Cannabis', 'Rodney', 'Casarez', '367 E. State Line Rd.', '', 'Toledo', '43612', '', 'rcasarez@grassrootscannabis.com', 1, 'MMCPP00100', 2, 1001, 3, getutcdate(), getutcdate(), '')

update client
set phone = null
where phone = ''

select cl.name, ct.name as ClientType, cl.License, cl.ContactFirstName, cl.ContactLastName, cl.Address1, cl.Address2, cl.city, cl.PostalCode, cl.Phone, cl.Email
from client cl
left join clienttype ct on cl.ClientTypeId = ct.id
order by cl.Name


