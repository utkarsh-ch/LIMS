/*
Purpose:  Replaces QA DB with a Copy of Production DB

AFFECTED:  NCLimsQA

Author: Dudley Chapman
*/


drop database if exists NCLimsMich
go
create database NCLimsMich as copy of NCLims
go


-- Set DB to NCLimsMich then execute the following:
DROP USER IF EXISTS nclimsproduser
GO
CREATE USER nclimsmichuser FROM LOGIN nclimsmichuser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsmichuser'
GO




