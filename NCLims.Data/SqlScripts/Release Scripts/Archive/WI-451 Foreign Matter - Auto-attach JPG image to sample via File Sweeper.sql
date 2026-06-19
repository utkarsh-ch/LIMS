declare @labid int
set @labid = (select id from lab where slug = 'NCTL')

insert into instrumenttype (name, MeasurementType, DataFolder, LabId, InstrumentFileparser, active, deleted, createdon, modifiedon)
values ('Microscope', 'Visual Inspection', 'ForeignMatter', @labid, 6, 1, 0, getutcdate(), getutcdate())


