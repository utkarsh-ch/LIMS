/*
Purpose:  Replaces QA DB with a Copy of Production DB

AFFECTED:  NCLimsQA

Author: Dudley Chapman
*/


--drop database if exists NCLimsQA
--go
--create database NCLimsQA as copy of NCLims
--go


-- Set DB to NCLimsQA then execute the following:
DROP USER IF EXISTS nclimsproduser
GO
CREATE USER nclimsqauser FROM LOGIN nclimsqauser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsqauser'
GO

DROP USER IF EXISTS zohoproduser
GO
CREATE USER zohoqauser WITH PASSWORD = 'KprF95&%lR2yX6N';
GO
EXEC sp_addrolemember N'db_datareader', N'zohoqauser'
GO





