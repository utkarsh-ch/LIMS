/*
Purpose:  Replaces Staging DB with a Copy of Production DB

AFFECTED:  NCLimsStaging DB

Author: Dudley Chapman
*/

-- Set to master DB
--drop database if exists NCLimsStaging
--go
--create database NCLimsStaging as copy of NCLims
--go


-- Set DB to NCLimsStaging then execute the following:
DROP USER IF EXISTS nclimsproduser
GO
CREATE USER nclimsstaginguser FROM LOGIN nclimsstaginguser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsstaginguser'
GO




