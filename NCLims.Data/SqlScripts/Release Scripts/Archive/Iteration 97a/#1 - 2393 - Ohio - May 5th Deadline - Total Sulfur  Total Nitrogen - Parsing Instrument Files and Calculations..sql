-- Script for Nitrogen and Sulfur Analysis Setup

BEGIN TRAN

-- First, insert the instrument types
INSERT INTO InstrumentType (
    Active,
    Deleted,
    Name,
    MeasurementType,
    DataFolder,
    LabId,
    InstrumentFileParser,
    CreatedOn,
    ModifiedOn
)
VALUES
(1, 0, 'Elemental', 'Elemental', 'Elemental', 1001, 9, GETDATE(), GETDATE()),
(1, 0, 'Nitrogen', 'Nitrogen', 'Nitrogen', 1001, 10, GETDATE(), GETDATE()),
(1, 0, 'Sulfur', 'Sulfur', 'Sulfur', 1001, 11, GETDATE(), GETDATE());

-- Common variables
DECLARE @labid INT = (SELECT id FROM Lab WITH (NOLOCK) WHERE slug = 'NCTL');
DECLARE @transitionDate DATETIME = '4/30/2025'

UPDATE panel SET InstrumentTypeId = (SELECT Id FROM InstrumentType WHERE Name='Nitrogen' AND Active=1) 
WHERE slug = 'NITRO' AND LabId = @labId

UPDATE panel SET InstrumentTypeId = (SELECT Id FROM InstrumentType WHERE Name='Sulfur' AND Active=1) 
WHERE slug = 'SULF' AND LabId = @labId

-- Drop if exists and create temp table
IF OBJECT_ID('tempdb..#casTable') IS NOT NULL DROP TABLE #casTable;
CREATE TABLE #casTable (
    Name NVARCHAR(100), 
    Cas NVARCHAR(100), 
    Computed BIT, 
    HasCoA BIT, 
    CoAName NVARCHAR(100), 
    SuperScript NVARCHAR(100), 
    CcCompoundName NVARCHAR(100), 
    Lloq FLOAT, 
    Uloq FLOAT, 
    AnalyteAlias NVARCHAR(100)
);

-- Preload Panel and InstrumentType IDs
DECLARE 
    @nitrogenPanelId INT,
    @sulfurPanelId INT,
    @nitrogenInstrumentTypeId INT,
    @sulfurInstrumentTypeId INT;

-- Get Nitrogen Panel details
SELECT 
    @nitrogenPanelId = Id, 
    @nitrogenInstrumentTypeId = InstrumentTypeId
FROM Panel WITH (NOLOCK)
WHERE Slug = 'NITRO' AND LabId = @labid;

-- Get Sulfur Panel details
SELECT 
    @sulfurPanelId = Id, 
    @sulfurInstrumentTypeId = InstrumentTypeId
FROM Panel WITH (NOLOCK)
WHERE Slug = 'SULF' AND LabId = @labid;

-- =========================================
-- PART 1: NITROGEN ANALYSIS SETUP
-- =========================================

TRUNCATE TABLE #casTable;
INSERT INTO #casTable VALUES ('Nitrogen', '7727-37-9', 0, 1, 'Nitrogen', NULL, 'nutrients', NULL, NULL, 'Nitrogen');

-- Analyte
UPDATE A
SET 
	A.Cas = c.Cas,
    A.Computed = C.Computed,
    A.CcCompoundName = C.CcCompoundName,
    A.Active = 1,
    A.Deleted = 0,
    A.ModifiedOn = GETUTCDATE()
FROM Analyte A
JOIN #casTable C ON A.Cas = 'NITRO'

-- PanelAnalyte
-- =====================
-- Update existing records
UPDATE pa
SET 
    pa.ComputeReplicate = ct.Computed,
    pa.ComputeAggregate = ct.Computed,
    pa.EffectiveStartDate = @transitionDate,
    pa.EffectiveEndDate = '9999-01-01',
    pa.Active = 1,
    pa.Deleted = 0,
    pa.ModifiedOn = GETUTCDATE()
FROM PanelAnalyte pa
JOIN Analyte an ON  pa.AnalyteId = an.Id
join #casTable ct On ct.Cas = an.Cas
WHERE pa.PanelId = @nitrogenPanelId;

-- Insert missing records
INSERT INTO PanelAnalyte
    (PanelId, AnalyteId, ComputeReplicate, ComputeAggregate, EffectiveStartDate, EffectiveEndDate, ForceLoqsToNull, ForceManualPresenceToFalse, Active, Deleted, CreatedOn, ModifiedOn)
SELECT 
    @nitrogenPanelId, an.Id, ct.Computed, ct.Computed, @transitionDate, '9999-01-01', 0, 0, 1, 0, GETUTCDATE(), GETUTCDATE()
FROM #casTable ct
JOIN Analyte an ON ct.Cas = an.Cas
WHERE NOT EXISTS (
    SELECT 1 FROM PanelAnalyte pa WHERE pa.PanelId = @nitrogenPanelId AND pa.AnalyteId = an.Id and pa.Active = 1
);

-- =====================
-- InstrumentTypeAnalyte
-- =====================
-- Update existing records
UPDATE ita
SET 
    ita.AnalyteAlias = ct.AnalyteAlias,
    ita.ModifiedOn = GETUTCDATE()
FROM InstrumentTypeAnalyte ita
JOIN #casTable ct ON 1=1
JOIN Analyte an ON ct.Cas = an.Cas
WHERE ita.AnalyteId = an.Id AND ita.InstrumentTypeId = @nitrogenInstrumentTypeId AND ct.AnalyteAlias IS NOT NULL;

-- Insert missing records
INSERT INTO InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias, CreatedOn, ModifiedOn)
SELECT an.Id, @nitrogenInstrumentTypeId, ct.AnalyteAlias, GETUTCDATE(), GETUTCDATE()
FROM #casTable ct
JOIN Analyte an ON ct.Cas = an.Cas
WHERE ct.AnalyteAlias IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM InstrumentTypeAnalyte ita WHERE ita.AnalyteId = an.Id AND ita.InstrumentTypeId = @nitrogenInstrumentTypeId and ita.AnalyteAlias = ct.AnalyteAlias
);


-- =========================================
-- PART 2: SULFUR ANALYSIS SETUP (Repeat with updated values)
-- =========================================
TRUNCATE TABLE #casTable;
INSERT INTO #casTable VALUES ('Sulfur', '7704-34-9', 0, 1, 'Sulfur', NULL, 'nutrients', NULL, NULL, 'Sulfur');

-- Analyte
UPDATE A
SET 
	A.Cas = C.Cas,
    A.Computed = C.Computed,
    A.CcCompoundName = C.CcCompoundName,
    A.Active = 1,
    A.Deleted = 0,
    A.ModifiedOn = GETUTCDATE()
FROM Analyte A
JOIN #casTable C ON A.Cas = 'SULF'


-- PanelAnalyte 
-- =====================
-- Update existing records
UPDATE pa
SET 
    pa.ComputeReplicate = ct.Computed,
    pa.ComputeAggregate = ct.Computed,
    pa.EffectiveStartDate = @transitionDate,
    pa.EffectiveEndDate = '9999-01-01',
    pa.Active = 1,
    pa.Deleted = 0,
    pa.ModifiedOn = GETUTCDATE()
FROM PanelAnalyte pa
JOIN #casTable ct ON 1=1
JOIN Analyte an ON ct.Cas = an.Cas
WHERE pa.PanelId = @sulfurPanelId AND pa.AnalyteId = an.Id;

-- Insert missing records
INSERT INTO PanelAnalyte
    (PanelId, AnalyteId, ComputeReplicate, ComputeAggregate, EffectiveStartDate, EffectiveEndDate, ForceLoqsToNull, ForceManualPresenceToFalse, Active, Deleted, CreatedOn, ModifiedOn)
SELECT 
    @sulfurPanelId, an.Id, ct.Computed, ct.Computed, @transitionDate, '9999-01-01', 0, 0, 1, 0, GETUTCDATE(), GETUTCDATE()
FROM #casTable ct
JOIN Analyte an ON ct.Cas = an.Cas
WHERE NOT EXISTS (
    SELECT 1 FROM PanelAnalyte pa WHERE pa.PanelId = @sulfurPanelId AND pa.AnalyteId = an.Id and pa.Active = 1
);

-- =====================
-- InstrumentTypeAnalyte 
-- =====================
-- Update existing records
UPDATE ita
SET 
    ita.AnalyteAlias = ct.AnalyteAlias,
    ita.ModifiedOn = GETUTCDATE()
FROM InstrumentTypeAnalyte ita
JOIN #casTable ct ON 1=1
JOIN Analyte an ON ct.Cas = an.Cas
WHERE ita.AnalyteId = an.Id AND ita.InstrumentTypeId = @sulfurInstrumentTypeId AND ct.AnalyteAlias IS NOT NULL;

-- Insert missing records
INSERT INTO InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias, CreatedOn, ModifiedOn)
SELECT an.Id, @sulfurInstrumentTypeId, ct.AnalyteAlias, GETUTCDATE(), GETUTCDATE()
FROM #casTable ct
JOIN Analyte an ON ct.Cas = an.Cas
WHERE ct.AnalyteAlias IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM InstrumentTypeAnalyte ita WHERE ita.AnalyteId = an.Id AND ita.InstrumentTypeId = @sulfurInstrumentTypeId AND ita.AnalyteAlias = ct.AnalyteAlias
);


-- COMMIT TRAN
-- ROLLBACK TRAN

