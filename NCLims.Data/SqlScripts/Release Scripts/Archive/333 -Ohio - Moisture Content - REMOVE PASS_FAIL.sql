-- Remove limit from MoistureContent

update al
  set UpperLimit = null
    from Panel p
  join PanelAnalyte pa on pa.PanelId = p.Id
  join Analyte a on pa.AnalyteId = a.Id
  join AnalyteLimit al on al.AnalyteId = a.Id
  join Lab l on p.LabId = l.Id
  join State s on l.StateId = s.Id
  where p.Name = 'Moisture Content'
    and s.Abbreviation = 'OH'
