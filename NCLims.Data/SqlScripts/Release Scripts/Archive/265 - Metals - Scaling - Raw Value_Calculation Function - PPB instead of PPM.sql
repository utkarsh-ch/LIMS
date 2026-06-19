-- update MeasuredUnits from units
-- and apply ppb for Heavy Metals

update p
 set Units = 'ppm'
from Panel p
  join Lab l on p.LabId = l.Id
  join State s on l.StateId = s.Id
 where p.Name = 'Heavy Metals'
   and s.Abbreviation = 'OH'

 update p
 set MeasuredUnits = Units
from Panel p
  join Lab l on p.LabId = l.Id
  join State s on l.StateId = s.Id
   and s.Abbreviation = 'OH'

 update p
 set MeasuredUnits = 'ppb'
from Panel p
  join Lab l on p.LabId = l.Id
  join State s on l.StateId = s.Id
 where p.Name = 'Heavy Metals'
   and s.Abbreviation = 'OH'