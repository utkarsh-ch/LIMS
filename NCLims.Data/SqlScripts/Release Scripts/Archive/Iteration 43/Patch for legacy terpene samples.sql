begin tran

insert into instrumenttypeanalyte (analyteid, instrumenttypeid, analytealias)
values
(54, 12, 'Phellandrene <alpha->'),
(47, 12, 'Ocimene <(E)-, beta->'),
(48, 12, 'Pinene <beta->'),
(62, 12, 'Carene <delta-3->'),
(172, 12, 'Nerolidol <(E)->'),
(81, 12, 'Sabinene')

select an.cas, an.name, ita.*
from InstrumentTypeAnalyte ita
join analyte an on ita.analyteid = an.id
join panelanalyte pa on an.id = pa.analyteid
join panel p on pa.panelid = p.id and p.slug = 'TERPS'
join InstrumentType it on ita.InstrumentTypeId = it.id and it.labid = 1003
where p.labid = 1003
order by an.name

insert into instrumenttypeanalyteloq(analyteid, instrumenttypeid, stateid, instrumentlloq, active, deleted)
values
(54, 12, 3, 2.5, 1, 0), 
(47, 12, 3, 2.5, 1, 0), 
(48, 12, 3, 2.5, 1, 0), 
(62, 12, 3, 2.5, 1, 0), 
(172, 12, 3, 2.5, 1, 0), 
(81, 12, 3, 2.5, 1, 0) 


-- commit
-- rollback
