BEGIN TRANSACTION;

-- Step 1: Get StateId and LabId
DECLARE @StateId INT, @LabId INT;
SELECT 
    @StateId = StateId,
    @LabId = Id
FROM Lab
WHERE Slug = 'NCTL';

-- Step 2: Insert Test Categories
INSERT INTO TestCategory (Active, Deleted, Name, StateId, CreatedOn, ModifiedOn)
VALUES 
(1, 0, 'Infused Single Serving Unit', @StateId, GETDATE(), GETDATE()),
(1, 0, 'Raw Single Serving Unit', @StateId, GETDATE(), GETDATE());

-- Step 3: Get TestCategory IDs
DECLARE @InfusedId INT = (
    SELECT Id FROM TestCategory
    WHERE Name = 'Infused Single Serving Unit' AND StateId = @StateId
);
DECLARE @RawId INT = (
    SELECT Id FROM TestCategory
    WHERE Name = 'Raw Single Serving Unit' AND StateId = @StateId
);

-- Step 4: Insert parent panels
INSERT INTO Panel (
    Active, Deleted, Name, Slug, TestCategoryId, CreatedOn, ModifiedOn, 
    LabId, PanelGroupName, QualitativeFirst, RequiresMoistureContent, 
    AllowPartialAnalytes, WithinScope, ScaleFactor, PanelType 
)
VALUES
(1, 0, 'Infused Single Serving Unit', 'INFUSED', @InfusedId, GETDATE(), GETDATE(), 
 @LabId, 'Infused Group', 0, 0, 0, 0, 1, 0),
(1, 0, 'Raw Single Serving Unit', 'RAW', @RawId, GETDATE(), GETDATE(), 
 @LabId, 'Raw Group', 0, 0, 0, 0, 1, 0);

-- Step 5: Get parent panel IDs
DECLARE @InfusedPanelId INT = (
    SELECT Id FROM Panel WHERE Slug = 'INFUSED' AND LabId = @LabId
);
DECLARE @RawPanelId INT = (
    SELECT Id FROM Panel WHERE Slug = 'RAW' AND LabId = @LabId
);

-- Step 6: Get child panel IDs
DECLARE 
    @PEST  INT = (SELECT Id FROM Panel WHERE Slug = 'PEST' AND LabId = @LabId),
    @MYCO  INT = (SELECT Id FROM Panel WHERE Slug = 'MYCO' AND LabId = @LabId),
    @HM    INT = (SELECT Id FROM Panel WHERE Slug = 'HM' AND LabId = @LabId),
    @MICRO INT = (SELECT Id FROM Panel WHERE Slug = 'MICRO' AND LabId = @LabId),
    @POT_NONPLANT  INT = (SELECT Id FROM Panel WHERE Slug = 'POT' AND Name LIKE '%Cannabinoids PP%' AND LabId = @LabId),
    @POT_PLANT     INT = (SELECT Id FROM Panel WHERE Slug = 'POT' AND Name LIKE '%Cannabinoids Flower%' AND LabId = @LabId),
    @FM    INT = (SELECT Id FROM Panel WHERE Slug = 'FM' AND LabId = @LabId),
    @RSA   INT = (SELECT Id FROM Panel WHERE Slug = 'RSA' AND LabId = @LabId),
    @MC    INT = (SELECT Id FROM Panel WHERE Slug = 'MC' AND LabId = @LabId),
    @WA    INT = (SELECT Id FROM Panel WHERE Slug = 'WA' AND LabId = @LabId);

-- Step 7: Map child panels to INFUSED
INSERT INTO PanelPanel (ParentPanelId, ChildPanelId, CreatedOn, ModifiedOn)
VALUES
(@InfusedPanelId, @PEST, GETDATE(), GETDATE()),
(@InfusedPanelId, @MYCO, GETDATE(), GETDATE()),
(@InfusedPanelId, @HM, GETDATE(), GETDATE()),
(@InfusedPanelId, @MICRO, GETDATE(), GETDATE()),
(@InfusedPanelId, @POT_NONPLANT, GETDATE(), GETDATE()),
(@InfusedPanelId, @FM, GETDATE(), GETDATE()),
(@InfusedPanelId, @RSA, GETDATE(), GETDATE()),
(@InfusedPanelId, @MC, GETDATE(), GETDATE()),
(@InfusedPanelId, @WA, GETDATE(), GETDATE());

-- Step 8: Map child panels to RAW (exclude RSA)
INSERT INTO PanelPanel (ParentPanelId, ChildPanelId, CreatedOn, ModifiedOn)
VALUES
(@RawPanelId, @PEST, GETDATE(), GETDATE()),
(@RawPanelId, @MYCO, GETDATE(), GETDATE()),
(@RawPanelId, @HM, GETDATE(), GETDATE()),
(@RawPanelId, @MICRO, GETDATE(), GETDATE()),
(@RawPanelId, @POT_PLANT, GETDATE(), GETDATE()),
(@RawPanelId, @FM, GETDATE(), GETDATE()),
(@RawPanelId, @MC, GETDATE(), GETDATE()),
(@RawPanelId, @WA, GETDATE(), GETDATE());

-- ✅ Final step: commit or rollback
-- COMMIT TRANSACTION;
-- ROLLBACK TRANSACTION;
