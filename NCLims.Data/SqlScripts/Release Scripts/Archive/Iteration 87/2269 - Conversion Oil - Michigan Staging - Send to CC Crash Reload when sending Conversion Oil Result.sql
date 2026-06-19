
begin tran

--commit
--rollback

update panel
set CcTestPackageId=189860, CcCategoryName='Miscellaneous'
where Slug='CO'
  
--commit
--rollback

