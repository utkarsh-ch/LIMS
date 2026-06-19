/*
 Add LoqExtractionVolume for Terpenes
*/

/*select p.Name as PanelName, a.Name as AnalyteName, ital.* */
update ital
   set ital.Loq = 10,
       ital.LoqExtractionVolume = .0075
  from Panel p
  join PanelAnalyte pa on pa.PanelId = p.Id
  join Analyte a on pa.AnalyteId = a.Id
  join InstrumentTypeAnalyte ita on ita.AnalyteId = a.Id
  join InstrumentType it on ita.InstrumentTypeId = it.Id
  join InstrumentTypeAnalyteLoq ital on ital.AnalyteId = a.Id
 where p.Name = 'Terpenes'
