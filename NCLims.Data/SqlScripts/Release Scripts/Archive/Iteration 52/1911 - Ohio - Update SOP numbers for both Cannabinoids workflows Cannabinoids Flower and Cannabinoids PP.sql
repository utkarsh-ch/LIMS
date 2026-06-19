/* Script was run as hotfix on Staging and Production

begin tran

select p.Name, p.LabId, p.PlantSop, p.NonPlantSop
  from Panel p
 where Slug = 'POT'
  and LabId = (select Id from Lab where  StateId = (select Id from State where Abbreviation = 'OH'))

  update Panel
     set PlantSop = 'SOP-140',
	     NonPlantSop = 'SOP-140'
 where Slug = 'POT'
  and LabId = (select Id from Lab where  StateId = (select Id from State where Abbreviation = 'OH'))

select p.Name, p.LabId, p.PlantSop, p.NonPlantSop
  from Panel p
 where Slug = 'POT'
  and LabId = (select Id from Lab where  StateId = (select Id from State where Abbreviation = 'OH'))

--rollback
--commit

*/

