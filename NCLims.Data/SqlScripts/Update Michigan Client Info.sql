------ Insert Clients


--alter table [AZLIMSMICH].NCLimsMich.dbo.Client
--alter column clienttypeid int null

declare @stateid int
select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

declare @labid int
set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')


insert into [AZLIMSMICH].NCLimsMich.dbo.Client
(Name, DbaName, ContactFirstName, ContactLastName, Address1, Address2, city, postalcode, phone, email,  license, stateid, labid, active, deleted, CreatedOn, ModifiedOn)
select  top 1 with ties
xc.MetrcName,
xc.DbaName,
xc.ContactFirstName, xc.ContactLastName, xc.Address1, xc.Address2, xc.city, xc.Zip, xc.Phone, xc.email, xc.License,
@stateid, @labid ,
1, 0, '1/8/2010', '1/8/2010'
from xClients xc
where xc.MetrcName not in (select name from [AZLIMSMICH].NCLimsMich.dbo.Client where labid = @labid)
order by row_number() over (partition by xc.MetrcName order by xc.metrcname)

update cl
set 
cl.ContactFirstName = xcl.ContactFirstName,
cl.ContactLastName = xcl.ContactLastName
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.ContactFirstName is not null and xcl.ContactFirstName <> '')

update cl
set 
cl.dbaName = xcl.dbaname
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.dbaName is not null and xcl.dbaName <> '')

update cl
set 
cl.phone = xcl.phone
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.phone is not null and xcl.phone <> '')

update cl
set 
cl.Address1 = xcl.Address1
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.Address1 is not null and xcl.Address1 <> '')

update cl
set 
cl.Address2 = xcl.Address2
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.Address2 is not null and xcl.Address2 <> '')

update cl
set 
cl.city = xcl.city
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.city is not null and xcl.city <> '')

update cl
set 
cl.PostalCode = xcl.zip
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.zip is not null and xcl.zip <> '')

update cl
set 
cl.phone = xcl.phone
from [AZLIMSMICH].NCLimsMich.dbo.Client cl
join xclients xcl on cl.name = xcl.MetrcName
where (xcl.phone is not null and xcl.phone <> '')



--declare @stateid int
--select @stateid = (select id from [AZLIMSMICH].NCLimsMich.dbo.State where Abbreviation = 'MI')

--declare @labid int
--set @labid = (select id from [AZLIMSMICH].NCLimsMich.dbo.Lab where slug = 'NCTLM')

------ Insert into Client License
insert into [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense
(Name, LicenseNumber, ClientLicenseTypeId, clientid, active, deleted, CreatedOn, ModifiedOn)
select  top 1 with ties
xc.License,
xc.License,
case 
    when xc.License like 'GR%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Medical Grower' and StateId = @stateid)
    when xc.License like 'AU-G%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Adult Use Grower' and StateId = @stateid)
    when xc.License like 'AU-P%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Adult Use Processor' and StateId = @stateid)
    when xc.License like 'PR%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Medical Processor' and StateId = @stateid)
    when xc.License like 'CA%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Caregiver' and StateId = @stateid)
    when xc.License like 'SC%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Medical SCF' and StateId = @stateid)
    when xc.License like 'AU-SC%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Adult Use SCF' and StateId = @stateid)
    when xc.License like 'AU-MB%' then (select id from [AZLIMSMICH].NCLimsMich.dbo.ClientLicenseType where name = 'Microbusiness' and StateId = @stateid)
end,
cl.id,
1, 0, GETUTCDATE(), GETUTCDATE()
from xclients xc
left join [AZLIMSMICH].NCLimsMich.dbo.Client cl on xc.MetrcName = cl.Name and cl.labid = @labid
where xc.MetrcName is not null
and xc.License not in (select LicenseNumber from [AZLIMSMICH].NCLimsMich.dbo.ClientStateLicense)
order by row_number() over (partition by xc.License order by xc.metrcname)

select * from [AZLIMSMICH].NCLimsMich.dbo.Client
order by Name