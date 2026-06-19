begin tran

declare @LabId as int = (select Id from Lab where Slug='NCTL')

insert into InstrumentType(Active, Deleted, Name, MeasurementType, DataFolder, LabId, InstrumentFileParser)
Values(1, 0, 'Moisture Oven', 'Moisture Content', 'Moisture', @LabId, 8)

--rollback
--commit
