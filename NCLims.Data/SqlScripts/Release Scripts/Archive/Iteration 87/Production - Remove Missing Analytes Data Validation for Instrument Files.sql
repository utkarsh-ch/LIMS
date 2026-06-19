
-- 2268 Mich - Production - Remove "Missing Analytes" Data Validation for Instrument Files

begin tran

--commit
--rollback

select p.Slug, p.AllowPartialAnalytes
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTLM'
and p.Slug = 'TERPS'

update p
set p.AllowPartialAnalytes = 1
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTLM'
and p.Slug = 'TERPS'

select p.Slug, p.AllowPartialAnalytes
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTLM'
and p.Slug = 'TERPS'



