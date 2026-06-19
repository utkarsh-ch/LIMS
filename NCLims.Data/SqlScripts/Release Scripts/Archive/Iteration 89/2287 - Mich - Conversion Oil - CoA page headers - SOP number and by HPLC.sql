begin tran

--commit
--rollback

update Panel
set InstrumentTypeId = 8, NonPlantSop = 'SOP-530'
  where LabId = 1003
    and Slug = 'CO'

select LabId, Name, Slug, PlantSop, NonPlantSop, InstrumentTypeId 
  from Panel
  where LabId = 1003
    and Slug = 'CO'
