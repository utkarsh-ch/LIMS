/*
Change Panels Units for Cannabinoids Flower and ForeignMatter
*/

update Panel 
  Set Units = 'mg/g'
where Name = 'Cannabinoids Flower'

update Panel 
  Set Units = null
where Name = 'Foreign Matter'

update Panel 
  Set Units = 'ppb'
where Name = 'Heavy Metals'