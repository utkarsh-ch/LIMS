BEGIN TRAN;

DECLARE @StateId INT, @AnalyteId INT, @AnalyteStateFileFormatId INT;

SELECT @StateId = StateId
FROM Lab
WHERE Slug= 'NCTL';

SELECT @AnalyteId = Id 
FROM Analyte
WHERE Cas= 'MOICON';

SELECT @AnalyteStateFileFormatId = asff.Id
FROM dbo.AnalyteStateFileFormat asff
WHERE asff.StateId   = @StateId
  AND asff.AnalyteId = @AnalyteId
  AND asff.ReportFileFormat LIKE '%Moisture Content (%) Infused Single Serving Unit,%';


UPDATE dbo.AnalyteStateFileFormat
SET ReportFileFormat = 
    '[!date!],[!metrcid!],Moisture Content (%) Infused Single Serving Unit,[!integralValue!],[!passfail!],[!notes!]'
WHERE Id = @AnalyteStateFileFormatId;

--COMMIT TRAN;
--ROLLBACK TRAN;