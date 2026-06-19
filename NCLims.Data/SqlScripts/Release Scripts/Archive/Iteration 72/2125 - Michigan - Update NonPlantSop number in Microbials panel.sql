-- Ran as hotfix on 7/15/2024

--begin tran

--update p
--set p.NonPlantSop = 'NCTL SOP-510/511/512/524'
----select p.*
--from panel p
--join lab l on p.labid = l.Id
--where p.Slug = 'MICRO'
--and l.Slug = 'NCTLM'

--select p.* from panel p
--join lab l on p.labid = l.Id
--where p.Slug = 'MICRO'
--and l.Slug = 'NCTLM'

--commit
--rollback


