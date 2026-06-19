BEGIN TRAN;

DECLARE @LabId_NCTL INT = (SELECT Id FROM Lab WHERE Slug = 'NCTL');
DECLARE @LabId_NCTLM INT = (SELECT Id FROM Lab WHERE Slug = 'NCTLM');

DECLARE @PanelId_NCTL INT;
INSERT INTO Panel (
    Active, Deleted, Name, CreatedOn, ModifiedOn, LabId,
    ScaleFactor, SignificantDigits, Slug, PanelType,
    PanelGroupName, AllowPartialAnalytes, AccreditationImage, WithinScope
)
VALUES (
    1, 0, 'Plant Pathogens', GETDATE(), GETDATE(), @LabId_NCTL,
    1, 0, 'PLANTPATH', 23,
    'Plant Pathogens', 1, 'PJLA Logo - North Coast.jpg', 0
);
SET @PanelId_NCTL = SCOPE_IDENTITY();

DECLARE @PanelId_NCTLM INT;
INSERT INTO Panel (
    Active, Deleted, Name, CreatedOn, ModifiedOn, LabId,
    ScaleFactor, SignificantDigits, Slug, PanelType,
    PanelGroupName, AllowPartialAnalytes, AccreditationImage, WithinScope
)
VALUES (
    1, 0, 'Plant Pathogens', GETDATE(), GETDATE(), @LabId_NCTLM,
    1, 0, 'PLANTPATH', 23,
    'Plant Pathogens', 1, 'PJLA Logo - North Coast.jpg', 0
);
SET @PanelId_NCTLM = SCOPE_IDENTITY();

DECLARE @AnalyteId INT;

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Hop Latent Viroid', 0, GETDATE(), 'HLVD');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Lettuce Chlorosis Virus', 0, GETDATE(), 'LETTCHLOR');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Cannabis Cryptic Virus', 0, GETDATE(), 'CANNCRYPT');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Tobacco Mosaic Virus', 0, GETDATE(), 'TOBACCOMOSAIC');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Phytophthora', 0, GETDATE(), 'PHYTOPHTHORA');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Rhizoctonia Solani', 0, GETDATE(), 'RSOLANI');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Pan Fusarium', 0, GETDATE(), 'PANFUSARIUM');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Fusarium Oxysporum', 0, GETDATE(), 'FUSARIUMOXYSPORUM');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Powdery Mildew', 0, GETDATE(), 'POWDERYMILDEW');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Botrytis', 0, GETDATE(), 'BOTRYTIS');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Pan Pythium', 0, GETDATE(), 'PANPYTHIUM');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, Cas) VALUES (1, 0, 'Russet Mites', 0, GETDATE(), 'RUSSETMITES');
SET @AnalyteId = SCOPE_IDENTITY();
INSERT INTO PanelAnalyte (PanelId, AnalyteId, CreatedOn, Active, Deleted) VALUES
(@PanelId_NCTL, @AnalyteId, GETDATE(), 1, 0),
(@PanelId_NCTLM, @AnalyteId, GETDATE(), 1, 0);

-- COMMIT;
-- ROLLBACK;
