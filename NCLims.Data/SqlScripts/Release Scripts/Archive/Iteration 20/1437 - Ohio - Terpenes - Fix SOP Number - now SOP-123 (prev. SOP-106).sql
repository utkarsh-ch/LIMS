select p.PlantSop, p. NonPlantSop, p.Slug, p.LabId
  from Panel p
 where Slug = 'TERPS'
   and p.LabId = (select id from lab where Slug = 'NCTL')

begin tran
 update Panel
 set PlantSop = 'NCTL-SOP-123',  NonPlantSop = 'NCTL-SOP-123'
 where Slug = 'TERPS'
   and LabId = (select id from lab where Slug = 'NCTL')


select p.PlantSop, p. NonPlantSop, p.Slug, p.LabId
  from Panel p
 where Slug = 'TERPS'
   and p.LabId = (select id from lab where Slug = 'NCTL')

--rollback
--commit
