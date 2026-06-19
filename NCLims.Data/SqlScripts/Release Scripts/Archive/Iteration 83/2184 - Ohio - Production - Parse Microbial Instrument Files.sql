
begin tran

--commit
--rollback

  DECLARE @InstrumentTypeId int = (Select Id from InstrumentType where Name = '3M Petrifilm' and LabId = 1001)

  insert into InstrumentTypeAnalyte(AnalyteId, InstrumentTypeId, AnalyteAlias) 
  select a.Id, @InstrumentTypeId, case when a.Cas = 'TABAC' then 'AC'
  WHEN a.Cas = 'BTGN' THEN 'EB'
  WHEN a.Cas = 'TOTCOLI' THEN 'CC'
  WHEN a.Cas = 'STEC' THEN 'STEC'
  WHEN a.Cas = 'SALM' THEN 'Salmonella'
  WHEN a.Cas = 'TYAM' THEN 'YM'
  ELSE a.Cas END AS Alias
  from Panel p
  join PanelAnalyte pa on pa.PanelId = p.Id
  join Analyte a on pa.AnalyteId = a.Id
  where p.Slug = 'MICRO' and p.LabId = '1001' 

  
--commit
--rollback

