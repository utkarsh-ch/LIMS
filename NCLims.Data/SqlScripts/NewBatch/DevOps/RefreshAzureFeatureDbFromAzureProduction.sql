/*
Purpose:  Replaces QA DB with a Copy of Production DB

AFFECTED:  NCLimsQA

Author: Dudley Chapman
*/



-- Set DB to NCLimsMich then execute the following:
DROP USER IF EXISTS nclimsproduser
GO
CREATE USER nclimsfeatureuser FROM LOGIN nclimsfeatureuser
GO
EXEC sp_addrolemember N'db_owner', N'nclimsfeatureuser'
GO




