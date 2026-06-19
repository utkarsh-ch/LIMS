-- Applied to Production 04/21/2025

BEGIN TRAN
-- ROLLBACK
-- COMMIT

-- -- Wrong solution --
--UPDATE PanelAnalyteConstituent
--SET EffectiveEndDate = '2025-04-21'
--WHERE ConstituentPanelAnalyteId IN (
--    SELECT pa.Id
--    FROM PanelAnalyte pa
--    JOIN Panel p ON p.Id = pa.PanelId
--    WHERE pa.AnalyteId = (
--        SELECT Id FROM Analyte WHERE CAS = '28172-17-0' -- THCV
--    )
--    AND p.LabId = 1001 -- Ohio
--);

UPDATE PanelAnalyteConstituent
SET EffectiveEndDate = '2025-04-20 23:59:59.9999999'
--select pac.Id, pac.ComputedPanelAnalyteId, pac.ConstituentPanelAnalyteId, pac.* 
--   from PanelAnalyteConstituent pac
WHERE ConstituentPanelAnalyteId IN (
    SELECT pa.Id
    FROM PanelAnalyte pa
    JOIN Panel p ON p.Id = pa.PanelId
    WHERE pa.AnalyteId = (
        SELECT Id FROM Analyte WHERE CAS = '28172-17-0' -- THCV
    )
	  AND p.LabId = 1001) -- Ohio 
  AND ComputedPanelAnalyteId IN (
    SELECT pa.Id
    FROM PanelAnalyte pa
    JOIN Panel p ON p.Id = pa.PanelId
    WHERE pa.AnalyteId = (
        SELECT Id FROM Analyte WHERE CAS = 'TOTTHC' -- TOTTHC
    )
	AND p.LabId = 1001 -- Ohio
	)

-- Verifies four rows and two with new EffectiveEndDate
select pac.EffectiveEndDate, a.Name, a.Cas, a2.Name, a2.Cas, p.Slug, p.Name, p2.Slug, p2.Name, pac.ComputedPanelAnalyteId, pac.ConstituentPanelAnalyteId, pac.* 
  from PanelAnalyteConstituent pac
  join PanelAnalyte pa on pac.ConstituentPanelAnalyteId = pa.Id
  join Panel p on pa.PanelId = p.Id
  join PanelAnalyte pa2 on pac.ComputedPanelAnalyteId = pa2.Id
  join Panel p2 on pa2.PanelId = p2.Id
  join analyte a on pa.AnalyteId = a.Id
  join analyte a2 on pa2.AnalyteId = a2.Id
 where ConstituentPanelAnalyteId in (61,62)
   --AND ComputedPanelAnalyteId in (97, 98)
   AND p.LabId = 1001 -- Ohio
   AND p2.LabId = 1001 -- Ohio


select p.Name, ancomp.name, anconst.name, spaconst.EffectiveStartDate, spaconst.EffectiveEndDate
from PanelAnalyteConstituent spac
join PanelAnalyte spacomp on spac.ComputedPanelAnalyteId = spacomp.Id
join analyte ancomp on spacomp.AnalyteId = ancomp.Id
join PanelAnalyte spaconst on spac.ConstituentPanelAnalyteId = spaconst.Id
join analyte anconst on spaconst.AnalyteId = anconst.Id
join panel p on spacomp.panelId = p.Id
 where 1 = 1
and p.Slug = 'POT'
and p.labid = 1001
order by p.Name, ancomp.name
 