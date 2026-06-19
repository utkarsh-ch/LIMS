/*
Purpose:  Replaces QA DB with a Copy of Production DB

AFFECTED:  NCLimsQA

Author: Dudley Chapman
*/


drop database if exists NCLimsQA
go
create database NCLimsQA as copy of NCLimsMich
go


-- Set DB to NCLimsQA then execute the following:
DROP USER IF EXISTS nclimsmichuser
GO
CREATE USER nclimsqauser FROM LOGIN nclimsqauser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsqauser'
GO




