/*
 *  DON'T RUN THIS SCRIPT DURING A RELEASE.  This script is used in diagnosing PotencyTarget problems.
*/


-- Find samples in a manifest with N of the same kind.

-- SELECT TOP 1000 m.Id as ManifestId, m.ReceivedOn as ManifestReceivedOn, s.LabSampleNr, ptg.TargetGroup, s.ItemBrand, spa.AverageResult, spa.AveragePc, spa.PotencyTargetDifference, spa.PotencyOffTarget, spa.PotencyTargetType
--FROM sample s
--JOIN manifest m ON s.ManifestId = m.Id
--JOIN ClientStateLicense csl ON m.ClientStateLicenseId = csl.Id
--JOIN Client cl ON csl.ClientId = cl.Id
--JOIN ItemCategory ic ON s.ItemCategoryId = ic.Id
--JOIN PotencyTargetGroup ptg ON ptg.ItemCategoryId = ic.Id
--Join SamplePanel sp on sp.SampleId = s.Id
--join Panel p on sp.PanelId = p.Id
--join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id
--Join Analyte an on spa.AnalyteId = an.Id
--JOIN
--    (
--        SELECT m.Id AS ManifestId, s.ItemBrand, ptg.TargetGroup
--        FROM sample s
--        JOIN manifest m ON s.ManifestId = m.Id
--        JOIN ClientStateLicense csl ON m.ClientStateLicenseId = csl.Id
--        JOIN ItemCategory ic ON s.ItemCategoryId = ic.Id
--        JOIN PotencyTargetGroup ptg ON ptg.ItemCategoryId = ic.Id
--        GROUP BY m.Id, ptg.TargetGroup, s.ItemBrand
--        HAVING COUNT(1) = 2
--    ) g
--ON g.ManifestId = m.Id
--AND g.ItemBrand = s.ItemBrand
--AND g.TargetGroup = ptg.TargetGroup
--where p.Slug = 'POT'
--and an.Cas = 'TOTTHC'
--and spa.AverageResult is not null
--and spa.PotencyTargetDifference is not null
--ORDER BY m.Id,  s.ItemBrand DESC;

--Find the average of same-kind samples that are historical to a given sample.

DECLARE @LabSampleNr INT = 147917;  -- Replace with your given sample ID
Select Avg(hist.AverageREsult), Avg(hist.AveragePc)
from
(select s2.LabSampleNr, cl2.Id as ClientId, s2.ItemBrand, spa2.AverageResult, spa2.AveragePc
FROM sample s2
JOIN manifest m2 ON s2.ManifestId = m2.Id
JOIN ClientStateLicense csl2 ON m2.ClientStateLicenseId = csl2.Id
JOIN Client cl2 ON csl2.ClientId = cl2.Id
JOIN ItemCategory ic2 ON s2.ItemCategoryId = ic2.Id
JOIN PotencyTargetGroup ptg2 ON ptg2.ItemCategoryId = ic2.Id
Join SamplePanel sp2 on sp2.SampleId = s2.Id
join Panel p2 on sp2.PanelId = p2.Id
join SamplePanelAnalyte spa2 on spa2.SamplePanelId = sp2.Id
Join Analyte an2 on spa2.AnalyteId = an2.Id
Join Sample s
  on s.LabSampleNr = @LabSampleNr
JOIN manifest m ON s.ManifestId = m.Id
JOIN ClientStateLicense csl ON m.ClientStateLicenseId = csl.Id
JOIN Client cl ON csl.ClientId = cl.Id
JOIN ItemCategory ic ON s.ItemCategoryId = ic.Id
JOIN PotencyTargetGroup ptg ON ptg.ItemCategoryId = ic.Id
where s2.ItemBrand = s.ItemBrand
and cl2.Id = cl.Id
and ptg2.Id = ptg.Id
and p2.Slug = 'POT'
and spa2.AverageResult is not null
and an2.Cas = 'TOTTHC' 
and s2.LabSampleNr < s.LabSampleNr) hist
--order by s.LabSampleNr) as hist

--update samplepanelanalyte
--set averageresult = null, averagepc = null
--where id = 11275319

 
-- Find the manifest for a particular sample
declare @manifestId int = 
(select m.id
from manifest m
join sample s on s.manifestId = m.Id
--where s.labSampleNr = 163027
where s.labSampleNr = 163005)


-- Show the potency results for samples in a given manifest   
SELECT m.Id as ManifestId, s.LabSampleNr, ptg.TargetGroup, s.ItemBrand, s.PotencyTargetUnit, an.Name, sp.Id as spId, spa.Id as spaId, spa.AverageResult, spa.AveragePc, spa.PotencyTargetLow, spa.PotencyTargetHigh, spa.PotencyTargetDifference, spa.PotencyOffTarget, s.PotencyTargetType, sp.Id, spa.ModifiedOn
FROM sample s
JOIN manifest m ON s.ManifestId = m.Id
JOIN ClientStateLicense csl ON m.ClientStateLicenseId = csl.Id
JOIN Client cl ON csl.ClientId = cl.Id
JOIN ItemCategory ic ON s.ItemCategoryId = ic.Id
JOIN PotencyTargetGroup ptg ON ptg.ItemCategoryId = ic.Id
Join SamplePanel sp on sp.SampleId = s.Id
join Panel p on sp.PanelId = p.Id
join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id
Join Analyte an on spa.AnalyteId = an.Id
   where p.Slug = 'POT'
and an.Cas = 'TOTTHC'
   --and m.Id = 28072
--   and m.MetrcManifestId = 'M99999997777'
  and m.Id = @manifestId
   order by s.ItemBrand, s.LabSampleNr, an.Name



   select an.Name, sp.Id, spa.*
   from samplepanelanalyte spa 
   join samplepanel sp on spa.SamplePanelId = sp.Id
   join panel p on sp.panelid = p.id
   join sample s on sp.sampleId = s.Id
   join analyte an on spa.AnalyteId = an.Id
   where sp.Id in (597110,597119,628996,629005)
   and an.cas = 'TOTTHC'
   order by sp.Id




