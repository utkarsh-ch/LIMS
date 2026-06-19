

WITH RankedAnalytes AS (
    SELECT
        spa.SamplePanelId,
        sp.SampleId,
        spa.PotencyTargetType,
        ROW_NUMBER() OVER (PARTITION BY sp.SampleId ORDER BY spa.Id DESC) AS RowNum
    FROM SamplePanelAnalyte spa
    JOIN SamplePanel sp ON spa.SamplePanelId = sp.Id
	JOIN Panel p on sp.PanelId=p.Id
	Where p.Slug='POT' and spa.PotencyTargetType is not null
)

UPDATE s
SET s.PotencyTargetType = ra.PotencyTargetType
FROM Sample s
JOIN RankedAnalytes ra ON s.Id = ra.SampleId
WHERE ra.RowNum = 1;
