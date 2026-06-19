select p.Id, p.Slug, p.Name, p.LabId
  from Panel p
 where p.Slug like 'POT%'

begin tran

update Panel 
set Slug = 'POTF'
 where Name = 'Cannabinoids Flower'

 update Panel 
set Slug = 'POTPP'
 where Name = 'Cannabinoids PP'

select p.Id, p.Slug, p.Name, p.LabId
  from Panel p
 where p.Slug like 'POT%'

 --rollback
 --commit
