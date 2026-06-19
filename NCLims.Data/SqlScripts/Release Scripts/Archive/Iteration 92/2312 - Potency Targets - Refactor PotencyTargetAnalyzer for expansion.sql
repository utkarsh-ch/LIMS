-- 2312 - Potency Targets - Refactor PotencyTargetAnalyzer for expansion

begin tran

--commit
--rollback

update s
set s.PotencyTargetType = 
  case spa.PotencyTargetType
    when 1 then 'UserSupplied'
    when 2 then 'HistoricalAverage'
    when 3 then 'ManifestAverage'
    when 4 then 'ManifestPair'
  end
--select spa.*
from samplepanelanalyte spa
join samplepanel sp on spa.SamplePanelId = sp.Id
join sample s on sp.SampleId = s.Id
join analyte an on spa.analyteId = an.Id
where an.cas = 'TOTTHC'
and spa.PotencyTargetType is not null

update s
set s.PotencyTargetType = 
  case spa.PotencyTargetType
    when 1 then 'UserSupplied'
    when 2 then 'HistoricalAverage'
    when 3 then 'ManifestAverage'
    when 4 then 'ManifestPair'
  end
--select spa.*
from samplepanelanalyte spa
join samplepanel sp on spa.SamplePanelId = sp.Id
join sample s on sp.SampleId = s.Id
join analyte an on spa.analyteId = an.Id
where an.cas = 'TOTCBD'
and spa.PotencyTargetType is not null

update spa
set spa.PotencyTargetHigh = s.ThcPotencyTargetHigh,
spa.PotencyTargetLow = s.ThcPotencyTargetLow
--select an.Name, spa.*
from samplepanelanalyte spa
join samplepanel sp on spa.SamplePanelId = sp.Id
join sample s on sp.SampleId = s.Id
join analyte an on spa.analyteId = an.Id
where an.cas = 'TOTTHC'
and (s.ThcPotencyTargetHigh is not null or s.ThcPotencyTargetLow is not null)

update spa
set spa.PotencyTargetHigh = s.CbdPotencyTargetHigh,
spa.PotencyTargetLow = s.CbdPotencyTargetLow
--select top 100 s.*
from samplepanelanalyte spa
join samplepanel sp on spa.SamplePanelId = sp.Id
join sample s on sp.SampleId = s.Id
join analyte an on spa.analyteId = an.Id
where an.cas = 'TOTCBD'
and (s.CbdPotencyTargetHigh is not null or s.CbdPotencyTargetLow is not null)






