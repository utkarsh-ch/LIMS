drop table if exists [dbo].[ximportAnalyteCoAFormat]
drop table if exists [dbo].[ximportAnalyteLimit]
drop table if exists [dbo].[ximportAnalytes]
drop table if exists [dbo].[ximportClients]
drop table if exists [dbo].[ximportClientType]
drop table if exists [dbo].[ximportcompositepanels]
drop table if exists [dbo].[ximportInstrumentType]
drop table if exists [dbo].[ximportInstrumentTypeAnalyte]
drop table if exists [dbo].[ximportInstrumentTypeLoq]
drop table if exists [dbo].[ximportItemCategory]
drop table if exists [dbo].[ximportItemType]
drop table if exists [dbo].[ximportLab]
drop table if exists [dbo].[ximportPanelAnalytes]
drop table if exists [dbo].[ximportPanels]
drop table if exists [dbo].[ximportstate]
drop table if exists [dbo].[ximportStateFileFormat]
drop table if exists [dbo].[ximportUsers]

select an.Cas, an.Name as AnalyteName, asf.ReportFileFormat, asf.ReportPercent, it.Name as ItemType, ic.Name as ItemCategory, tc.Name as TestCategory
from analytestatefileformat asf
join analyte an on asf.AnalyteId = an.id
left join ItemCategory ic on asf.ItemCategoryId = ic.id
left join itemType it on asf.ItemTypeId = it.id
left join TestCategory tc on asf.TestCategoryId = tc.id
join state st on asf.StateId = st.id
where st.Abbreviation = 'OH'
order by an.name

-- Paste results of above query into spreadsheet.  
-- In the spreadsheet, replace all the NULL with '' or nothing.

-- Create import table in target DB.

/****** Object:  Table [dbo].[XimportStateFileFormats]    Script Date: 1/26/2021 2:22:31 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[XimportStateFileFormats](
	[Cas] [nvarchar](50) NOT NULL,
	[AnalyteName] [nvarchar](150) NOT NULL,
	[ReportFileFormat] [nvarchar](150) NOT NULL,
	[ReportPercent] [bit],
	[ItemType] [nvarchar](150) NOT NULL,
	[ItemCategory] [nvarchar](150) NOT NULL,
	[TestCategory] [nvarchar](150) NOT NULL
) ON [PRIMARY]
GO

-- Paste updated spreadsheet data into XimportStateFileFormats
-- Run the following queries

delete asf
from AnalyteStateFileFormat asf
join state st on asf.StateId = st.id
where st.Abbreviation = 'OH'

insert into AnalyteStateFileFormat
(AnalyteId, ItemTypeId, ItemCategoryId, TestCategoryId, stateid, ReportFileFormat, ReportPercent, active, deleted, createdon, modifiedon)
select an.id, it.id, ic.id, tc.id, s.id, xisf.ReportFileFormat, xisf.ReportPercent, 1, 0, getutcdate(), getutcdate()
from XimportStateFileFormats xisf
join analyte an on xisf.cas = an.cas
join state s on s.Abbreviation = 'OH'
left join ItemType it on xisf.ItemType = it.Name
left join ItemCategory ic on xisf.ItemCategory = ic.Name
left join testcategory tc on xisf.TestCategory = tc.name









