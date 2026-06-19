
BEGIN TRANSACTION;

DECLARE @StateId INT, @InfusedSingleServingUnitId INT, @RawSingleServingUnitId INT;

SELECT @StateId = StateId
FROM Lab
WHERE Slug = 'NCTL';

SELECT @InfusedSingleServingUnitId = Id
FROM TestCategory
WHERE Name = 'Infused Single Serving Unit'  AND StateId = @StateId;

SELECT @RawSingleServingUnitId = Id
FROM TestCategory
WHERE Name = 'Raw Single Serving Unit'  AND StateId = @StateId;

UPDATE TestCategory
SET CcTestPackageId = CASE 
    WHEN Id = @InfusedSingleServingUnitId THEN 215074
    WHEN Id = @RawSingleServingUnitId THEN 215070
END
WHERE Id IN (@InfusedSingleServingUnitId, @RawSingleServingUnitId);

-- COMMIT TRANSACTION;
-- ROLLBACK TRANSACTION;
