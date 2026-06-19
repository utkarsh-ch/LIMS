begin tran

--truncate table FieldAuditLog
--select count(*) from FieldAuditLog


---- Panel ----
-- Ohio - 1001
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor ,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Nutrients', 'NUT', 1001, 1, 0, 17, 'Nutrients', 1)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Virus', 'VIR', 1001, 1, 0, 18, 'Virus', 1)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Plant Sex', 'SEX', 1001, 1, 0, 19, 'Plant Sex', 1)
	   
-- Michigan - 1003
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor ,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Nutrients', 'NUT', 1003, 1, 0, 17, 'Nutrients', 2)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Virus', 'VIR', 1003, 1, 0, 18, 'Virus', 2)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Plant Sex', 'SEX', 1003, 1, 0, 19, 'Plant Sex', 2)


---- Analyte ----
-- Ohio and Michigan
insert into Analyte (Active, Deleted, [Name], Cas, Computed) values (1, 0, 'Nutrients', 'NUT', 0) 
insert into Analyte (Active, Deleted, [Name], Cas, Computed) values (1, 0, 'Virus', 'VIR', 0) 
insert into Analyte (Active, Deleted, [Name], Cas, Computed) values (1, 0, 'Plant Sex', 'SEX', 0)

---- Panel Analyte ----

-- Ohio
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Analyte where Cas = 'NUT'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'VIR' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Analyte where Cas = 'VIR'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'SEX' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Analyte where Cas = 'SEX'))

-- Michigan
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Analyte where Cas = 'NUT'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'VIR' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Analyte where Cas = 'VIR'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'SEX' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Analyte where Cas = 'SEX'))

-- rollback  commit


