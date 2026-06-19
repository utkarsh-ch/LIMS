begin tran

--commit
--rollback

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE NormalizedName = 'LIMSAPI')
BEGIN
    INSERT INTO AspNetRoles (Name, NormalizedName, ConcurrencyStamp)
    VALUES ('LimsApi', 'LIMSAPI', NEWID());
END





