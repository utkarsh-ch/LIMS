USE [master]
GO

/****** Object:  LinkedServer [AZLIMSQA]    Script Date: 12/8/2020 10:03:51 AM ******/
EXEC master.dbo.sp_addlinkedserver @server = N'AZLIMSQA', @srvproduct=N'', @provider=N'SQLNCLI', @datasrc=N'lims5000.database.windows.net', @catalog=N'NCLimsQA'
 /* For security reasons the linked server remote logins password is changed with ######## */
EXEC master.dbo.sp_addlinkedsrvlogin @rmtsrvname=N'AZLIMSQA',@useself=N'False',@locallogin=NULL,@rmtuser=N'limsadmin',@rmtpassword='YXx2enk$HKvY1H&Bz&m770FY'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'collation compatible', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'data access', @optvalue=N'true'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'dist', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'pub', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'rpc', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'rpc out', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'sub', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'connect timeout', @optvalue=N'0'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'collation name', @optvalue=null
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'lazy schema validation', @optvalue=N'false'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'query timeout', @optvalue=N'0'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'use remote collation', @optvalue=N'true'
GO

EXEC master.dbo.sp_serveroption @server=N'AZLIMSQA', @optname=N'remote proc transaction promotion', @optvalue=N'true'
GO


