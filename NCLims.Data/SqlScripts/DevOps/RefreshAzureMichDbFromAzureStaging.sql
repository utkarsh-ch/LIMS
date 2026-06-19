/*
Purpose:  Replaces QA DB with a Copy of Production DB

AFFECTED:  NCLimsQA

Author: Dudley Chapman
*/


drop database if exists NCLimsMich
go
create database NCLimsMich as copy of NCLimsStaging
go


-- Set DB to NCLimsMich then execute the following:
DROP USER IF EXISTS nclimsstaginguser
GO
CREATE USER nclimsmichuser FROM LOGIN nclimsmichuser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsmichuser'
GO

-- Run Redgate script to bring schema up to date.

-- Refresh the migrations table in NCLimsMich


delete from AZLIMSMICH.NCLimsMich.[dbo].[__EFMigrationsHistory]

insert into AZLIMSMICH.NCLimsMich.[dbo].[__EFMigrationsHistory]
select * from NCLimsMichLocal.[dbo].[__EFMigrationsHistory]

select * from AZLIMSMICH.NCLimsMich.[dbo].__EFMigrationsHistory




