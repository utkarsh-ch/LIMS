
declare @LabId as int = (select Id from Lab where Slug='NCTLM')

select p.LabId, p.Name, p.PlantSop, p.NonPlantSop
  from Panel p
  where p.Slug = 'MICRO'
    and p.LabId = @LabId

begin tran

update p
set PlantSop = 'NCTLM SOP-501/510/511/516/526'
  from Panel p
  where p.Slug = 'MICRO'
    and p.LabId = @LabId


select p.LabId, p.Name, p.PlantSop, p.NonPlantSop
  from Panel p
  where p.Slug = 'MICRO'
    and p.LabId = @LabId


--Rollback
--Commit
