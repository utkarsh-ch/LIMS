begin tran

-- rollback	commit	

---- Panel ----
-- Ohio - 1001

update panel set PanelGroupName = '', PanelType=0 where slug = 'NUT' and labid = 1001

insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Elemental Analysis', 'EA', 1001, 1, 0, 17, 'Total Sulfur', 1)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Total Sulfur', 'SULF', 1001, 1, 0, 17, 'Total Sulfur', 1)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Total Nitrogen', 'NITRO', 1001, 1, 0, 17, 'Total Nitrogen', 1)
	   
-- Michigan - 1003

update panel set PanelGroupName = '', PanelType=0 where slug = 'NUT' and labid = 1003

insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Elemental Analysis', 'EA', 1003, 1, 0, 17, 'Total Sulfur', 1)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Total Sulfur', 'SULF', 1003, 1, 0, 17, 'Total Sulfur', 2)
insert into panel (Active, Deleted, [Name], Slug, LabId, ScaleFactor,SignificantDigits, PanelType, PanelGroupName, DecimalFormatType) 
 values	(1, 0, 'Total Nitrogen', 'NITRO', 1003, 1, 0, 17, 'Total Nitrogen', 2)


---- Analyte ----
-- Ohio and Michigan
insert into Analyte (Active, Deleted, [Name], Cas, Computed) values (1, 0, 'Elemental Analysis', 'EA', 0) 
insert into Analyte (Active, Deleted, [Name], Cas, Computed) values (1, 0, 'Total Sulfur', 'SULF', 0) 
insert into Analyte (Active, Deleted, [Name], Cas, Computed) values (1, 0, 'Total Nitrogen', 'NITRO', 0)


---- Panel Analyte ----

-- Ohio
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'EA' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Analyte where Cas = 'SULF'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'SULF' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Analyte where Cas = 'SULF'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'NITRO' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Analyte where Cas = 'NITRO'))

insert into PanelPanel (ParentPanelId, ChildPanelId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Panel where Slug = 'EA' and LabId = ((select id from lab where slug = 'NCTL'))))
insert into PanelPanel (ParentPanelId, ChildPanelId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Panel where Slug = 'SULF' and LabId = ((select id from lab where slug = 'NCTL'))))
insert into PanelPanel (ParentPanelId, ChildPanelId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTL'))),
    (select Id from Panel where Slug = 'NITRO' and LabId = ((select id from lab where slug = 'NCTL'))))



-- Michigan
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'EA' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Analyte where Cas = 'SULF'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'SULF' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Analyte where Cas = 'SULF'))
insert into panelanalyte (PanelId, AnalyteId) values (
    (select Id from Panel where Slug = 'NITRO' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Analyte where Cas = 'NITRO'))

insert into PanelPanel (ParentPanelId, ChildPanelId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Panel where Slug = 'EA' and LabId = ((select id from lab where slug = 'NCTLM'))))
insert into PanelPanel (ParentPanelId, ChildPanelId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Panel where Slug = 'SULF' and LabId = ((select id from lab where slug = 'NCTLM'))))
insert into PanelPanel (ParentPanelId, ChildPanelId) values (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTLM'))),
    (select Id from Panel where Slug = 'NITRO' and LabId = ((select id from lab where slug = 'NCTLM'))))

--- Audit
select p.Id, p.name, p.LabId, a.Name, a.Cas
  from Panel p
  join PanelAnalyte pa on pa.PanelId = p.Id
  join Analyte a on pa.AnalyteId = a.Id
 where p.Name in ('Nutrients', 'Elemental Analysis', 'Total Sulfur', 'Total Nitrogen')

select ParentPanelId, ChildPanelId
  from PanelPanel
 where ParentPanelId in (
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTL')))  ,
    (select Id from Panel where Slug = 'NUT' and LabId = ((select id from lab where slug = 'NCTLM')))
	)

