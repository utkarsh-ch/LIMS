
  begin tran

  ------------- Validation for DocType ----------------

  select distinct 'Some records are missing DocType' from [AZXIMPORT].XImport.dbo.xDocType
  where DocType is null or  ltrim(rtrim(DocType)) = ''

  ------------- Validation for EffectiveDate ----------------

  select distinct 'Some records are missing EffectiveDate' from [AZXIMPORT].XImport.dbo.xDocType
  where EffectiveDate is null
  
  ------------- Validation for ExpirationDate ----------------

  select distinct 'Some records are missing ExpirationDate' from [AZXIMPORT].XImport.dbo.xDocType
  where ExpirationDate is null

   ------------- Validation for Email ----------------

  select distinct 'Some records are missing Email' from [AZXIMPORT].XImport.dbo.xDocType
  where Email is null or  ltrim(rtrim(Email)) = ''

   ------------- Validation for Emails that don't exist in AspNetUser Table ----------------

  select distinct 'Email not found in AspNetUser table', dt.Email from [AZXIMPORT].XImport.dbo.xDocType dt
  left join AspNetUsers u on dt.Email = u.Email
  where u.Email is null

  ------------- Validation for Lab that doesn't exist in Lab Table ----------------

  select distinct 'Some records are missing Lab', dt.Lab from [AZXIMPORT].XImport.dbo.xDocType dt
  left join Lab l on dt.Lab = l.Slug
  where l.Slug is null

  ------ Truncate UserDoC Table ------

  Delete from DocType

  Delete from UserDoC
  DBCC CHECKIDENT ('DocType', RESEED, 1)
  DBCC CHECKIDENT ('UserDoC', RESEED, 1)

    ------ Insert into DoCType ------

  insert into DoCType (Name, Active, Deleted, LabId)
  select distinct dt.DocType, 1, 0, l.Id from [AZXIMPORT].XImport.dbo.xDocType dt
  join lab l on dt.Lab = l.Slug

  ------ Insert into UserDoC ------

  insert into UserDoC(UserId, DoCTypeId, EffectiveDate, ExpirationDate, Active, Deleted)
  select distinct u.Id, d.Id,dt.EffectiveDate, dt.ExpirationDate, 1, 0 from [AZXIMPORT].XImport.dbo.xDocType dt
  join AspNetUsers u on dt.Email = u.Email
  join DoCType d on dt.DocType = d.Name

  -- commit
  -- rollback