begin tran

-- Updating State table to enable sending results to Metrc on UI
update [State]
set IncludeCoaFile=1 where Abbreviation='MI'

-- Inserting Metrc production Licenses
Insert Into LabLicense([Active]
      ,[Deleted]
      ,[Name]
      ,[LicenseNumber]
      ,[StateId]
      ,[LabId]
      ,[CreatedOn]
      ,[ModifiedOn]
      ,[ClientLicenseCategoryId]
      ,[SandBoxLicense])
Select 1, 0, 'AU-SC-000114', 'AU-SC-000114', 3, 1003, GETDATE() , GETDATE(), 2, '405R-X0001'

Insert Into LabLicense([Active]
      ,[Deleted]
      ,[Name]
      ,[LicenseNumber]
      ,[StateId]
      ,[LabId]
      ,[CreatedOn]
      ,[ModifiedOn]
      ,[ClientLicenseCategoryId]
      ,[SandBoxLicense])
Select 1, 0, 'SC-000019', 'SC-000019', 3, 1003, GETDATE() , GETDATE(), 1, '405R-X0001'

-- Updating Michigan lab to have production Metrc Vendor Key
update Lab
Set MetrcVendorKey='V421e9poVInnMlrUTLOPIlasFGA26Yl4ItA8ORL6xqCPUgyV'
Where Id=1003

-- Updating Adam's Michigan account to have production Metrc User Key
Update AspNetUsers
set MetrcUserKey='hHvlPna32BpeWaULV337Y4xuFljv2aOfXjPHAT-TTXZYGdkD'
where Email='Ascavonem@nctl.com'

-- Updating more users account to have production Metrc User Key
Update AspNetUsers
set MetrcUserKey='MPIZNauRIf8Wg9J2psmEJkcfgemlahSnH7xjMi0mTr7a3YPI'
where Email='lheckamanm@nctl.com'

Update AspNetUsers
set MetrcUserKey='cedPYXPMZ7dPUGACcO64Y4LWnucR4wpZUrT1SKvZOhHQwov3'
where Email='mfortunam@nctl.com'

Update AspNetUsers
set MetrcUserKey='fBpHrFrBM4ggUOKMWLL2Q3kK6EVjRaBgXp9hPI0xsl-6D6yi'
where Email='csnyder@nctl.com'

Update AspNetUsers
set MetrcUserKey='YehNAloC-nM-LAhT34RKQ8f0hgjkJFo8CZvtCw5WSX4GwBXI-6D6yi'
where Email='tstretch@nctl.com'

Update AspNetUsers
set MetrcUserKey='kPqjdmzOPR8OVftnxuw8MOmeX5TCkiKGh6JmLPMjHB3dOZ3E'
where Email='bpolakm@nctl.com'

Update AspNetUsers
set MetrcUserKey='VMX9MOAFDqvrelBkt4FOB9K5pJRmWT09Lsai3HrFbQY82d2X'
where UserName='rstinehelfer@nctl.com'

Update AspNetUsers
set MetrcUserKey='BbirZlOqPw7m88HtH-8uTtc-bLXyS53xlJ6vD8b7IrJ0qlMW'
where Email like '%ksevilla@nctl.com%'

--Rollback
--Commit
