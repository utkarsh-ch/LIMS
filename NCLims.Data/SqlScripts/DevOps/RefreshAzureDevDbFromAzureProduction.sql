/*
Purpose:  Replaces Dev DB with a Copy of Production DB

AFFECTED:  NCLimsDev

Author: Dudley Chapman
*/


drop database if exists NCLimsDev
go
create database NCLimsDev as copy of NCLims
go


-- Set DB to NCLimsDev then execute the following:
DROP USER IF EXISTS nclimsproduser
GO
CREATE USER nclimsdevuser FROM LOGIN nclimsdevuser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsdevuser'
GO




