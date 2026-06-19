-- =============================================
-- View: EffectivePrepBatchSopAnalyticalBatchSopView
-- Description: Returns the most recent effective PrepBatchSop to AnalyticalBatchSop mappings
-- Fixed: Fully qualified column references to resolve BACPAC export ambiguity
-- =============================================
CREATE OR ALTER VIEW dbo.EffectivePrepBatchSopAnalyticalBatchSopView
AS
WITH rankedRows AS (
    SELECT
        pbsa.Id,
        pbsa.PrepBatchSopId,
        pbsa.AnalyticalBatchSopId,
        pbsa.EffectiveOn,
        ROW_NUMBER() OVER (
            PARTITION BY pbsa.PrepBatchSopId
            ORDER BY pbsa.EffectiveOn DESC
        ) AS rn
    FROM dbo.PrepBatchSopAnalyticalBatchSop pbsa
    WHERE pbsa.EffectiveOn <= GETDATE()
      AND pbsa.Active = 1
      AND pbsa.Deleted = 0
)
SELECT
    ranked.Id,
    ranked.PrepBatchSopId,
    ranked.AnalyticalBatchSopId,
    ranked.EffectiveOn,  -- Fully qualified to avoid ambiguity
    bsop.Name AS AnalyticalSopName,
    bsop.Version AS AnalyticalSopVersion,
    bsop.LabId
FROM rankedRows ranked
INNER JOIN dbo.BatchSop bsop ON ranked.AnalyticalBatchSopId = bsop.Id
WHERE ranked.rn = 1;
