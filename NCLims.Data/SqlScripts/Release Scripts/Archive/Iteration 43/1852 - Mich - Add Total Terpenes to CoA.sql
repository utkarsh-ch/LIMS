/* Applied to Staging 04/14/2023 12:11 PM */
/* Applied to Production 04/14/2023 12:17 PM */



begin tran

select pa.*
  from PanelAnalyte pa
  join Panel p on pa.PanelId = p.Id and p.Slug = 'TERPS' and p.LabId = 1003
  where pa.AnalyteId = 195

  insert into PanelAnalyte (PanelId, AnalyteId, Computed)
   values (26, 195, 1)

select pa.*
  from PanelAnalyte pa
  join Panel p on pa.PanelId = p.Id and p.Slug = 'TERPS' and p.LabId = 1003
  where pa.AnalyteId = 195

/*
   --select s.Id, s.CreatedOn, s.LabSampleNr, sp.Id, spa.Id, spa.SamplePanelId,    
   select sp.Id as SamplePanelId, 195 as AnalyteId, 12 as InstrumentTypeId
     from Sample s
     join SamplePanel sp on sp.SampleId = s.Id
     left join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id and spa.AnalyteId = 195
     join Panel p on sp.PanelId = p.Id and p.Slug = 'TERPS' 
    where s.LabId = 1003 and s.CreatedOn >= '04/10/2023' --and spa.Id is null
    order by s.CreatedOn
*/

   select sp.Id as SamplePanelId, 195 as AnalyteId, 12 as InstrumentTypeId, 1, 0, 0
     from Sample s
     join SamplePanel sp on sp.SampleId = s.Id
     left join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id and spa.AnalyteId = 195
     join Panel p on sp.PanelId = p.Id and p.Slug = 'TERPS' 
    where s.LabId = 1003 and s.CreatedOn >= '04/10/2023' and spa.Id is null
    order by s.CreatedOn

    --rollback
    --commit
   insert into SamplePanelAnalyte (SamplePanelId, AnalyteId, InstrumentTypeId, Active, Deleted, Processed)
    select sp.Id as SamplePanelId, 195 as AnalyteId, 12 as InstrumentTypeId, 1, 0, 0
     from Sample s
     join SamplePanel sp on sp.SampleId = s.Id
     left join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id and spa.AnalyteId = 195
     join Panel p on sp.PanelId = p.Id and p.Slug = 'TERPS' 
    where s.LabId = 1003 and s.CreatedOn >= '04/10/2023' and spa.Id is null
    order by s.CreatedOn
   
   select sp.Id as SamplePanelId, 195 as AnalyteId, 12 as InstrumentTypeId, 1, 0, 0
     from Sample s
     join SamplePanel sp on sp.SampleId = s.Id
     left join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id and spa.AnalyteId = 195
     join Panel p on sp.PanelId = p.Id and p.Slug = 'TERPS' 
    where s.LabId = 1003 and s.CreatedOn >= '04/10/2023' and spa.Id is null
    order by s.CreatedOn

    --rollback
    --commit