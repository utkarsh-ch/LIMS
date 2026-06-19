/* 
    Story: 1377 - Ohio - Deadline May 2 - move "Total THC Plus" to "Total THC" and deprecate "Total THC Plus"
     * Task: 1388 - Remove Total THC Plus from user interfaces.
     * Task: 1387 - Remove Total THC Plus from our certificates of analysis
*/

/* 
    Task: 1388 - Remove Total THC Plus from user interfaces.
*/
select a.Name, a.Cas, p.LabId, p.Name, p.Slug
  from PanelAnalyte pa
  join Panel p on pa.PanelId = p.Id
  join Analyte a on pa.AnalyteId = a.Id
 where a.Cas LIKE 'TOTTHC%'  --expect 6 rows

 begin tran
 delete pa
   from PanelAnalyte pa
   join Analyte a on pa.AnalyteId = a.Id
  where a.Cas = 'TOTTHC+'
 
 select a.Name, a.Cas, p.LabId, p.Name, p.Slug
  from PanelAnalyte pa
  join Panel p on pa.PanelId = p.Id
  join Analyte a on pa.AnalyteId = a.Id
 where a.Cas LIKE 'TOTTHC%' --expect 4 rows

 --commit
 --rollback

 /* 
    Task: 1387 - Remove Total THC Plus from our certificates of analysis
*/
select a.Id, a.Name, a.Cas, acf.Id, acf.CoaName, acf.AnalyteId
  from AnalyteCoAFormat acf
  join Analyte a on acf.AnalyteId = a.Id
 where a.Cas LIKE 'TOTTHC%'  --expect 3 rows

begin tran
delete acf
  from AnalyteCoAFormat acf
  join Analyte a on acf.AnalyteId = a.Id
 where a.Cas = 'TOTTHC+'
 
select a.Id, a.Name, a.Cas, acf.Id, acf.CoaName, acf.AnalyteId
  from AnalyteCoAFormat acf
  join Analyte a on acf.AnalyteId = a.Id
 where a.Cas LIKE 'TOTTHC%'  --expect 2 rows

  --commit
 --rollback
