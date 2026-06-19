begin tran
select l.Id, l.Name, ll.* 
  from Lab	l
  join LabLicense ll on ll.LabId = l.Id
 where l.Id = 1001

insert into lablicense (Active, Deleted, [Name], LicenseNumber, StateId, LabId, ClientLicenseCategoryId, CCLabLicenseId) 
 values	(1, 0, 'CCL000014-00', 'CCL000014-00', 2, 1001, 1, 100543)

select l.Id, l.Name, ll.* 
  from Lab	l
  join LabLicense ll on ll.LabId = l.Id
 where l.Id = 1001

 --rollback commit