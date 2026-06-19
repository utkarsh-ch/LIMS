-- Deployed to Production 2025-05-12
begin tran
--commit
--rollback

--select p.name, an.cas, an.name
--from InstrumentTypeAnalyte ia
--join analyte an on ia.AnalyteId = an.Id
--join instrumentType it on ia.InstrumentTypeId = it.Id
--join panel p on it.Id = p.instrumenttypeid
--where it.name = 'Elemental'
--and an.name like 'Nickel%'

--update ia
--set ia.analyteid = (select id from analyte where cas = '13981-80-1')
--from InstrumentTypeAnalyte ia
--join analyte an on ia.AnalyteId = an.Id
--join instrumentType it on ia.InstrumentTypeId = it.Id
--join panel p on it.Id = p.instrumenttypeid
--where it.name = 'Elemental'
--and an.cas = '7440-02-0'


--select p.name, an.cas, an.name
--from InstrumentTypeAnalyte ia
--join analyte an on ia.AnalyteId = an.Id
--join instrumentType it on ia.InstrumentTypeId = it.Id
--join panel p on it.Id = p.instrumenttypeid
--where it.name = 'Elemental'
--and an.name like 'Nickel%'