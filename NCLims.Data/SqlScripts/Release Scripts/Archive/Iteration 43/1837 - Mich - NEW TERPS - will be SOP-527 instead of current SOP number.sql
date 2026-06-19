begin tran

declare @milabid int = 1003
update panel 
set PlantSop='NCTLM SOP-527', NonPlantSop='NCTLM SOP-527'
where labid = @miLabid and slug = 'TERPS'

-- commit
-- rollback