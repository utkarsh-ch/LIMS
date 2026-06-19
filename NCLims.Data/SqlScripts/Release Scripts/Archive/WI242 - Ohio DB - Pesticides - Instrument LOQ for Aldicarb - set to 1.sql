select *
from InstrumentTypeAnalyteLoq iloq
join instrumenttype it on iloq.InstrumentTypeId = it.id
join lab l on it.LabId = l.id
join analyte a on iloq.AnalyteId = a.id
where a.name = 'Aldicarb'

update iloq
set loq = 1.0
from InstrumentTypeAnalyteLoq iloq
join instrumenttype it on iloq.InstrumentTypeId = it.id
join lab l on it.LabId = l.id
join analyte a on iloq.AnalyteId = a.id
where a.name = 'Aldicarb' 

select *
from InstrumentTypeAnalyteLoq iloq
join instrumenttype it on iloq.InstrumentTypeId = it.id
join lab l on it.LabId = l.id
join analyte a on iloq.AnalyteId = a.id
where a.name = 'Aldicarb'