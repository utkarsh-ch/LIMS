
use NCLimsMichLocal

truncate table systemlog
truncate table FieldAuditLog
delete from LabCounter
delete from image

delete from labbatchsamplepanel
delete from labbatch
delete from reporthistory
delete from AspNetUserRoles
delete from AspNetUserTokens
delete from aspnetusers
delete from aspnetuserroles

delete from replicateresult
delete from reportfile
delete from rawresult
delete from rawdatafileerror
delete from rawdatafile
delete from SamplePanelAnalyte
delete from samplepanel
delete from [sample]
delete from manifest

delete from instrument
delete from lablicense

delete from panelanalyte
delete from panelpanel

delete from instrumenttypeanalyte
delete from fieldauditlog
delete from analytelimit
delete from analytecoaformat
delete from analytestatefileformat
delete from InstrumentTypeAnalyteLoq
delete from analyte
delete from panel

delete from instrumenttype

delete from clientstateLicense

delete from itemcategory
delete from itemtype
delete from sample
delete from testcategory

delete from client
delete from clienttype
delete from clientstatelicense
delete from clientlicensetype
delete from lab
delete from state

DBCC CHECKIDENT ('testcategory', RESEED, 1)
GO

DBCC CHECKIDENT ('reporthistory', RESEED, 1)
GO
DBCC CHECKIDENT ('systemlog', RESEED, 1)
GO
DBCC CHECKIDENT ('FieldAuditLog', RESEED, 1)
GO
DBCC CHECKIDENT ('LabCounter', RESEED, 1)
GO
DBCC CHECKIDENT ('labbatchsamplepanel', RESEED, 1)
GO
DBCC CHECKIDENT ('labbatch', RESEED, 1)
GO
DBCC CHECKIDENT ('replicateresult', RESEED, 1)
GO
DBCC CHECKIDENT ('reportfile', RESEED, 1)
GO
DBCC CHECKIDENT ('rawresult', RESEED, 1)
GO
DBCC CHECKIDENT ('rawdatafileerror', RESEED, 1)
GO
DBCC CHECKIDENT ('rawdatafile', RESEED, 1)
GO
DBCC CHECKIDENT ('SamplePanelAnalyte', RESEED, 1)
GO
DBCC CHECKIDENT ('samplepanel', RESEED, 1)
GO
DBCC CHECKIDENT ('[sample]', RESEED, 1)
GO
DBCC CHECKIDENT ('manifest', RESEED, 1)
GO
DBCC CHECKIDENT ('instrument', RESEED, 1)
GO
DBCC CHECKIDENT ('lablicense', RESEED, 1)
GO

/* No Identity Key
	DBCC CHECKIDENT ('panelanalyte', RESEED, 1)
	GO
	DBCC CHECKIDENT ('panelpanel', RESEED, 1)
	GO
	DBCC CHECKIDENT ('instrumenttypeanalyte', RESEED, 1)
	GO
*/
DBCC CHECKIDENT ('fieldauditlog', RESEED, 1)
GO
DBCC CHECKIDENT ('analytelimit', RESEED, 1)
GO
DBCC CHECKIDENT ('analytecoaformat', RESEED, 1)
GO
DBCC CHECKIDENT ('analytestatefileformat', RESEED, 1)
GO
DBCC CHECKIDENT ('InstrumentTypeAnalyteLoq', RESEED, 1)
GO
DBCC CHECKIDENT ('analyte', RESEED, 1)
GO
DBCC CHECKIDENT ('panel', RESEED, 1)
GO
DBCC CHECKIDENT ('instrumenttype', RESEED, 1)
GO
DBCC CHECKIDENT ('clientStateLicense', RESEED, 1)
GO
DBCC CHECKIDENT ('itemcategory', RESEED, 1)
GO
DBCC CHECKIDENT ('itemtype', RESEED, 1)
GO
DBCC CHECKIDENT ('sample', RESEED, 1)
GO
DBCC CHECKIDENT ('client', RESEED, 1)
GO
DBCC CHECKIDENT ('clienttype', RESEED, 1)
GO
DBCC CHECKIDENT ('lab', RESEED, 1)
GO
DBCC CHECKIDENT ('state', RESEED, 1)
GO
