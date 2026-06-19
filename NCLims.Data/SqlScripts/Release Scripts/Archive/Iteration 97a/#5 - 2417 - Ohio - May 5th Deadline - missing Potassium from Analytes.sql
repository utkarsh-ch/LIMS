-- Calcium
update Analyte set CAS = '14333-06-3' where Name='Calcium43'
update Analyte set CAS = '14255-03-9' where Name='Calcium44'

-- Potassium
update Analyte set CAS = '7440-09-07' where Name='Potassium'

-- Antimony
update Analyte set CAS = '14265-72-6' where Name='Antimony121'
update Analyte set CAS = '14119-16-5' where Name='Antimony123'

-- Nickel
INSERT INTO Analyte (Active, Deleted, Name, Computed, CreatedOn, ModifiedBy, ModifiedOn, Cas, LabId, StateId, CcCompoundName, oldId) 
VALUES (1, 0, 'Nickel60', 0, GETDATE(), NULL, GETDATE(), '13981-80-1', NULL, NULL, 'nickel', NULL);

update Analyte set CAS = '13981-81-2' where Name='Nickel62'