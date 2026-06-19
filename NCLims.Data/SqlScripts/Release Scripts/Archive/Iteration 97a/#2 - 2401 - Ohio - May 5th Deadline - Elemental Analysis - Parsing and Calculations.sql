-- Use a transaction in case anything goes wrong. Commit if it looks good.

begin tran

--commit
-- rollback

-- Fetch the LabId and the Id of the panel in question.
declare @labid int = (select id from lab where slug = 'NCTL')
declare @elementalPanelId int = (select id from Panel where slug = 'EA' and LabId = @labId)

-- This is the transition date for the switch to the new compounds.
declare @transitionDate datetime = '4/30/2025'
					
UPDATE panel SET InstrumentTypeId = (SELECT Id FROM InstrumentType WHERE Name='Elemental' AND Active=1) 
WHERE slug = 'EA' AND LabId = @labId


declare @casTable table (Name nvarchar(100), Cas nvarchar(100), Computed bit, HasCoA bit, 
                         CoAName nvarchar(100), SuperScript nvarchar(100), CcCompoundName nvarchar(100), Lloq float, Uloq float, AnalyteAlias nvarchar(100))

delete from @casTable 

-- Capture all the information mentioned above in the writeup.
insert into @casTable(Name, Cas, Computed, HasCoA, CoAName, SuperScript, CcCompoundName, Lloq, Uloq, AnalyteAlias)
values
('Lithium', '7439-93-2', 0, 1, 'Lithium', null, 'lithium', NULL, NULL, 'Lithium'),
('Beryllium', '7440-41-7', 0, 1, 'Beryllium', null, 'beryllium', NULL, NULL, 'Beryllium'),
('Boron', '7440-42-8', 0, 1, 'Boron', null, 'boron', NULL, NULL, 'Boron'),
('Sodium', '7440-23-5', 0, 1, 'Sodium', null, 'sodium', NULL, NULL, 'Sodium'),
('Magnesium', '7439-95-4', 0, 1, 'Magnesium', null, 'magnesium', NULL, NULL, 'Magnesium'),
('Aluminum', '7429-90-5', 0, 1, 'Aluminum', null, 'aluminum', NULL, NULL, 'Aluminum'),
('Phosphorous', '7723-14-0', 0, 1, 'Phosphorous', null, 'phosphorus', NULL, NULL, 'Phosphorous'),
('Potassium', '7/9/7440', 0, 1, 'Potassium', null, 'potassium', NULL, NULL, 'Potassium'),
('Calcium43', '7440-70-2', 0, 1, 'Calcium43', null, 'calcium', NULL, NULL, 'Calcium43'),
('Calcium44', '7440-70-2-dup', 0, 1, 'Calcium44', null, 'calcium', NULL, NULL, 'Calcium44'),
('Titanium', '7440-32-6', 0, 1, 'Titanium', null, 'titanium', NULL, NULL, 'Titanium'),
('Vanadium', '7440-62-2', 0, 1, 'Vanadium', null, 'vanadium', NULL, NULL, 'Vanadium'),
('Chromium', '7440-47-3', 0, 1, 'Chromium', null, 'chromium', NULL, NULL, 'Chromium'),
('Manganese', '7439-96-5', 0, 1, 'Manganese', null, 'manganese', NULL, NULL, 'Manganese'),
('Iron54', '7439-89-6', 0, 1, 'Iron54', null, 'iron', NULL, NULL, 'Iron54'),
('Nickel60', '7440-02-0', 0, 1, 'Nickel60', null, 'nickel', NULL, NULL, 'Nickel60'),
('Nickel62', '7440-02-0-dup', 0, 1, 'Nickel62', null, 'nickel', NULL, NULL, 'Nickel62'),
('Cobalt', '7440-48-4', 0, 1, 'Cobalt', null, 'cobalt', NULL, NULL, 'Cobalt'),
('Copper', '7440-50-8', 0, 1, 'Copper', null, 'copper', NULL, NULL, 'Copper'),
('Zinc', '7440-66-6', 0, 1, 'Zinc', null, 'zinc', NULL, NULL, 'Zinc'),
('Selenium', '7782-49-2', 0, 1, 'Selenium', null, 'selenium', NULL, NULL, 'Selenium'),
('Strontium', '7440-24-6', 0, 1, 'Strontium', null, 'strontium', NULL, NULL, 'Strontium'),
('Molybdenum', '7439-98-7', 0, 1, 'Molybdenum', null, 'molybdenum', NULL, NULL, 'Molybdenum'),
('Silver', '7440-22-4', 0, 1, 'Silver', null, 'silver', NULL, NULL, 'Silver'),
('Tin', '7440-31-5', 0, 1, 'Tin', null, 'tin', NULL, NULL, 'Tin'),
('Antimony121', '7440-36-0', 0, 1, 'Antimony121', null, 'antimony', NULL, NULL, 'Antimony121'),
('Antimony123', '7440-36-0-dup', 0, 1, 'Antimony123', null, 'antimony', NULL, NULL, 'Antimony123'),
('Barium', '7440-39-3', 0, 1, 'Barium', null, 'barium', NULL, NULL, 'Barium'),
('Thallium', '7440-28-0', 0, 1, 'Thallium', null, 'thallium', NULL, NULL, 'Thallium');

-- Insert any new analytes into the Analyte Table.  In this case they were all new.  In other cases,
-- these inserts might need to be conditional on them not already being in the Analyte table.

insert into Analyte (Cas, Name, Computed, CcCompoundName, Active, deleted, CreatedOn, ModifiedOn)
select ct.Cas, ct.Name, ct.Computed, ct.CcCompoundName, 1, 0, getutcdate(), getutcdate()
from @casTable ct
WHERE NOT EXISTS (
    SELECT 1 FROM Analyte a WHERE a.Cas = ct.Cas
);

-- Set up the new analytes in the panel.
insert into PanelAnalyte (PanelId, AnalyteId, ComputeReplicate, ComputeAggregate, EffectiveStartDate, EffectiveEndDate, ForceLoqsToNull, ForceManualPresenceToFalse, Active, deleted, CreatedOn, ModifiedOn)
select @elementalPanelId, an.Id, ct.Computed, ct.Computed, @transitionDate, '1/1/9999', 0, 0, 1, 0, getutcdate(), getutcdate()
from @casTable ct
join Analyte an on ct.Cas = an.Cas

UPDATE pa
SET 
    pa.Deleted = 1
FROM PanelAnalyte pa
JOIN Analyte an ON pa.AnalyteId = an.Id and an.Cas = '7704-34-9'
WHERE pa.PanelId = (select id from Panel where slug = 'EA' and LabId = 1001);

declare @instrumentTypeId int = (select InstrumentTypeId from panel where Id = @elementalPanelId)


-- Set up the aliases that the instrument uses as names for the analyte.
insert into InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias, CreatedOn, ModifiedOn)
select an.Id, @instrumentTypeId, ct.AnalyteAlias, getutcdate(), getutcdate()
from @casTable ct
join analyte an on ct.Cas = an.cas
where ct.AnalyteAlias is not null
 AND NOT EXISTS (
      SELECT 1
      FROM InstrumentTypeAnalyte ita
      WHERE ita.AnalyteId = an.Id
        AND ita.InstrumentTypeId = @instrumentTypeId
  );

-- Not shown in this script is the setting up of rows in the StateFileFormat Sudoku table for reporting to METRC.  This can be done using the Admin section of the Lims using export/import of that table.
