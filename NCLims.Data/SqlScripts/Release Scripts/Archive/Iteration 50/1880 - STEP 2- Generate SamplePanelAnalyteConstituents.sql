
------------------- Run this script directly on the target DB after the 1880 script is run ------------------------------------------

begin tran

update spa
set spa.ComputeReplicate = pa.ComputeReplicate,
    spa.ComputeAggregate = pa.ComputeAggregate

--select top 1000 s.LabSampleNr, l.Slug, p.Name, an.Name, pa.ComputeReplicate, pa.ComputeAggregate
from PanelAnalyte pa
join Panel p on pa.PanelId = p.id
join Analyte an on pa.AnalyteId = an.id
join Lab l on p.labId = l.Id
join SamplePanel sp on sp.PanelId = p.Id
join Sample s on sp.sampleId = s.Id
join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id and spa.AnalyteId = an.Id
--order by s.LabSampleNr desc, l.slug, p.Name, an.Name

delete from SamplePanelAnalyteConstituent

 insert into SamplePanelAnalyteConstituent (ComputedSamplePanelAnalyteId, ConstituentSamplePanelAnalyteId, Weighting)
 select spa.Id, constspa.Id, pac.Weighting
  --select top (10000) s.LabSampleNr, p.Name, spa.Id as SpaId, an.Name as ComputedAnalyte, constan.name as ConstituentAnalyte, pac.Weighting
  from PanelAnalyteConstituent pac
  join PanelAnalyte pa on pac.ComputedPanelAnalyteId = pa.Id
  join Analyte an on pa.AnalyteId = an.Id
  join panel p on pa.panelid = p.id

  join PanelAnalyte constpa on constpa.Id = pac.ConstituentPanelAnalyteId
  join Analyte constan on constpa.AnalyteId = constan.Id

  join SamplePanel sp on sp.panelid = p.id
  join Sample s on sp.sampleId = s.id
  join Manifest m on s.ManifestId = m.Id
  join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id and spa.AnalyteId = an.Id
  join SamplePanelAnalyte constspa on constspa.SamplePanelId = sp.Id and constspa.AnalyteId = constan.Id
  where pac.EffectiveStartDate <= m.ReceivedOn and m.ReceivedOn <= pac.EffectiveEndDate
--  order by p.labid, s.Id desc, p.Name, pac.ComputedPanelAnalyteId, pac.ConstituentPanelAnalyteId

--commit
--rollback
