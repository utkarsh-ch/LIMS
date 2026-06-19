
/* Applied to Production - 03/05/2025 */
begin tran
-- rollback
-- commit

update p 
   set AllowPartialAnalytes = 1 
 --select p.Slug, p.AllowPartialAnalytes
  from Panel p 
 where p.Slug = 'MICRO'
   and p.LabId = 1001

select p.Slug, p.AllowPartialAnalytes, LabId
  from Panel p 
 where p.Slug = 'MICRO'
   --and p.LabId = 1001