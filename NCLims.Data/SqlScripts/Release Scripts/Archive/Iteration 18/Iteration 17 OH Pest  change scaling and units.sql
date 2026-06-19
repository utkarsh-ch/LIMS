declare @labid int
set @labid = (select id from dbo.lab where slug = 'NCTL')

select p.ScaleFactor, p.Units
from panel p
where p.labid = @labid
and p.slug = 'PEST'

begin tran
update p
set p.scalefactor = 1, p.units = 'ppm'
--select *
from panel p
where p.labid = @labid
and p.slug = 'PEST'

select p.ScaleFactor, p.Units
from panel p
where p.labid = @labid
and p.slug = 'PEST'

--rollback
--commit
