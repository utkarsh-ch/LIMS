select *
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTLM'
and p.slug = 'POT'

begin tran

update p
set PlantSop = 'NCTLM SOP-504/520',
NonPlantSop = 'NCTLM SOP-504/520'
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTLM'
and p.slug = 'POT'

select *
from panel p
join lab l on p.labid = l.id
where l.slug = 'NCTLM'
and p.slug = 'POT'

--commit
--rollback