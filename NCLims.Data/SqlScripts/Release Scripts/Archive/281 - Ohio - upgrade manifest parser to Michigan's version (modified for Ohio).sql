/*
    Slugs used for manifest import
*/

-- Standard Tests-- Standard Tests
update Panel set Slug = 'POT' Where Name like 'Cannabinoids%'
update Panel set Slug = 'MICRO' Where Name = 'Microbials'
update Panel set Slug = 'RSA' Where Name = 'Residual Solvents'
update Panel set Slug = 'TERPS' Where Name = 'Terpenes'
update Panel set Slug = 'HM' Where Name = 'Heavy Metals'
update Panel set Slug = 'FM' Where Name = 'Foreign Matter'
update Panel set Slug = 'WA' Where Name = 'Water Activity'
update Panel set Slug = 'MC' Where Name = 'Moisture Content'
update Panel set Slug = 'CRA' Where Name = 'Chemical Residue Analysis'
update Panel set Slug = 'CRGC' Where Name = 'Chemical Residue GC'
update Panel set Slug = 'CRLC' Where Name = 'Chemical Residue LC'
update Panel set Slug = 'HOM' Where Name = ''
update Panel set Slug = 'VEA' Where Name = ''
update Panel set Slug = 'PEST' Where Name = 'Pesticides'
update Panel set Slug = 'MYCO' Where Name = 'Mycotoxins'
update Panel set Slug = 'OTHER' Where Name = 'Other'

-- Michigan Bundle
update Panel set Slug = 'RPM' Where Name = 'Raw Plant Material'

-- Ohio Bundles
update Panel set Slug = 'PANELA' Where Name = 'Panel A'
update Panel set Slug = 'PANELB' Where Name = 'Panel B'
update Panel set Slug = 'PANELC' Where Name = 'Panel C'
update Panel set Slug = 'PANELD1' Where Name = 'Panel D1'
update Panel set Slug = 'PANELD2' Where Name = 'Panel D2'
update Panel set Slug = 'PANELD3' Where Name = 'Panel D3'
update Panel set Slug = 'FMP' Where Name = 'Foreign Matter, Micro, Potency'
update Panel set Slug = 'NWA' Where Name = 'Full Panel minus Water Activity'

-- Remove Cresco Canary
delete pp 
from Panel p
join PanelPanel pp on pp.ParentPanelId = p.Id
where Name = 'Cresco Canary'

delete p  
from Panel p
where Name = 'Cresco Canary'

-- Add Research/Development Test Category for OH
insert into TestCategory 
    (Active, Deleted, Name, Description, StateId, CreatedOn, ModifiedBy, ModifiedOn)
values
    (1, 0, 'Research/Development', 'Research/Development', (Select Id From State Where Abbreviation = 'OH'), GETUTCDATE(), null, GETUTCDATE())

