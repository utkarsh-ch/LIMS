update analyte
set computed = 0
where cas = '168316-95-8'

insert into InstrumentTypeAnalyte
(analyteid, instrumenttypeid, analytealias, createdon, modifiedon)
values 
((select id from analyte where cas = '168316-95-8'),
3, 'Spinosad', getutcdate(), getutcdate())


select an.cas, an.name, an.computed, ita.*
from InstrumentTypeAnalyte ita
join analyte an on ita.AnalyteId = an.id


