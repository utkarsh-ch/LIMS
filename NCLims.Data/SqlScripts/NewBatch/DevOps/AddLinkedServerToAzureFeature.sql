USE [master]
GO

/****** Object:  LinkedServer [AZLIMSFEATURE]    Script Date: 12/8/2020 10:03:51 AM ******/
EXEC master.dbo.sp_addlinkedserver @server = N'AZLIMSFEATURE', @srvproduct=N'', @provider=N'SQLNCLI', @datasrc=N'lims5000.database.windows.net', @catalog=N'NCLimsFeature'
 /* For security reasons the linked server remote logins password is changed with ######## */
EXEC master.dbo.sp_addlinkedsrvlogin @rmtsrvname=N'AZLIMSFEATURE',@useself=N'False',@locallogin=NULL,@rmtuser=N'limsadmin',@rmtpassword='YXx2enk$HKvY1H&Bz&m770FY'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'collation compatible', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'data access', @optvalue=N'true'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'dist', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'pub', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'rpc', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'rpc out', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'sub', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'connect timeout', @optvalue=N'0'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'collation name', @optvalue=null
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'lazy schema validation', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'query timeout', @optvalue=N'0'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'use remote collation', @optvalue=N'true'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSFEATURE', @optname=N'remote proc transaction promotion', @optvalue=N'true'
GO


