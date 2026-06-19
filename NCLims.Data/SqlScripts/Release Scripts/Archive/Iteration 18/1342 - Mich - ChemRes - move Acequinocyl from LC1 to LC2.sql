/* 
    Story: 1342 - Mich - ChemRes - move Acequinocyl to LC1 from LC2
     * Task: 1403: DB Change move CAS = 57960-19-7 - 'Acequinocyl' from PanelAnaltye LC1 to LC2
     * Task: 1404: DB Change move CAS = 57960-19-7 - 'Acequinocyl' from InstrumentType and InstrumentTypeLoq LCMS to LCMSAPCI
*/

/*
    Task 1403: DB Change move CAS = 57960-19-7 - 'Acequinocyl' from PanelAnaltye LC1 to LC2
*/
select a.Cas, a.Name, p.Name
  from Analyte a
  join PanelAnalyte pa on pa.AnalyteId = a.Id and a.Cas = '57960-19-7'
  join Panel p on pa.PanelId = p.Id
 where p.slug = 'CRLC1' or p.slug = 'CRLC2'

begin tran
update pa
  set PanelId = (select id from panel where slug = 'CRLC2')
  from PanelAnalyte pa
 where pa.AnalyteId = (select id from Analyte where Cas = '57960-19-7')
   and pa.PanelId = (select id from Panel where Slug = 'CRLC1')

select a.Cas, a.Name, p.Name
  from Analyte a
  join PanelAnalyte pa on pa.AnalyteId = a.Id and a.Cas = '57960-19-7'
  join Panel p on pa.PanelId = p.Id
 where p.slug = 'CRLC1' or p.slug = 'CRLC2'

--rollback
--commit

/*
    Task 1404: DB Change move CAS = 57960-19-7 - 'Acequinocyl' from InstrumentType and InstrumentTypeLoq LCMS to LCMSAPCI
*/
 select a.Cas, a.Name, it.Id, it.MeasurementType, ital.InstrumentTypeId, ital.StateId, ita.InstrumentTypeId, ita.AnalyteAlias
   from Analyte a
   join InstrumentType it on it.LabId = (select Id from Lab where Slug = 'NCTLM') 
   join InstrumentTypeAnalyte ita on ita.AnalyteId = a.Id and ita.InstrumentTypeId = it.Id
   join InstrumentTypeAnalyteLoq ital on ital.AnalyteId = a.Id
 where a.Name = 'Acequinocyl'

 begin tran
 update ita
   set InstrumentTypeId = 18
   from Analyte a
   join InstrumentType it on it.LabId = (select Id from Lab where Slug = 'NCTLM') 
   join InstrumentTypeAnalyte ita on ita.AnalyteId = a.Id and ita.InstrumentTypeId = it.Id
   join InstrumentTypeAnalyteLoq ital on ital.AnalyteId = a.Id
 where a.Name = 'Acequinocyl'

  update ital
   set InstrumentTypeId = 18
   from Analyte a
   join InstrumentType it on it.LabId = (select Id from Lab where Slug = 'NCTLM') 
   join InstrumentTypeAnalyte ita on ita.AnalyteId = a.Id and ita.InstrumentTypeId = it.Id
   join InstrumentTypeAnalyteLoq ital on ital.AnalyteId = a.Id
 where a.Name = 'Acequinocyl'

select a.Cas, a.Name, it.Id, it.MeasurementType, ital.InstrumentTypeId, ital.StateId, ita.InstrumentTypeId, ita.AnalyteAlias
   from Analyte a
   join InstrumentType it on it.LabId = (select Id from Lab where Slug = 'NCTLM') 
   join InstrumentTypeAnalyte ita on ita.AnalyteId = a.Id and ita.InstrumentTypeId = it.Id
   join InstrumentTypeAnalyteLoq ital on ital.AnalyteId = a.Id
 where a.Name = 'Acequinocyl'

--rollback
--commit
