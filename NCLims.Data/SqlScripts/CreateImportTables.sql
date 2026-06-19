USE [NCLims]
GO
/****** Object:  Table [dbo].[ximportStateFileFormat]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportStateFileFormat]') AND type in (N'U'))
DROP TABLE [dbo].[ximportStateFileFormat]
GO
/****** Object:  Table [dbo].[ximportstate]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportstate]') AND type in (N'U'))
DROP TABLE [dbo].[ximportstate]
GO
/****** Object:  Table [dbo].[ximportPanels]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportPanels]') AND type in (N'U'))
DROP TABLE [dbo].[ximportPanels]
GO
/****** Object:  Table [dbo].[ximportPanelAnalytes]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportPanelAnalytes]') AND type in (N'U'))
DROP TABLE [dbo].[ximportPanelAnalytes]
GO
/****** Object:  Table [dbo].[ximportItemType]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportItemType]') AND type in (N'U'))
DROP TABLE [dbo].[ximportItemType]
GO
/****** Object:  Table [dbo].[ximportItemCategory]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportItemCategory]') AND type in (N'U'))
DROP TABLE [dbo].[ximportItemCategory]
GO
/****** Object:  Table [dbo].[ximportInstrumentTypeLoq]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportInstrumentTypeLoq]') AND type in (N'U'))
DROP TABLE [dbo].[ximportInstrumentTypeLoq]
GO
/****** Object:  Table [dbo].[ximportInstrumentTypeAnalyte]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportInstrumentTypeAnalyte]') AND type in (N'U'))
DROP TABLE [dbo].[ximportInstrumentTypeAnalyte]
GO
/****** Object:  Table [dbo].[ximportInstrumentType]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportInstrumentType]') AND type in (N'U'))
DROP TABLE [dbo].[ximportInstrumentType]
GO
/****** Object:  Table [dbo].[ximportcompositepanels]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportcompositepanels]') AND type in (N'U'))
DROP TABLE [dbo].[ximportcompositepanels]
GO
/****** Object:  Table [dbo].[ximportAnalytes]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportAnalytes]') AND type in (N'U'))
DROP TABLE [dbo].[ximportAnalytes]
GO
/****** Object:  Table [dbo].[ximportAnalyteLimit]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportAnalyteLimit]') AND type in (N'U'))
DROP TABLE [dbo].[ximportAnalyteLimit]
GO
/****** Object:  Table [dbo].[ximportAnalyteCoAFormat]    Script Date: 8/27/2020 10:05:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ximportAnalyteCoAFormat]') AND type in (N'U'))
DROP TABLE [dbo].[ximportAnalyteCoAFormat]
GO
/****** Object:  Table [dbo].[ximportAnalyteCoAFormat]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportAnalyteCoAFormat](
	[Analyte] [nvarchar](150) NOT NULL,
	[CoAName] [nvarchar](150) NULL,
	[CoABoldStyle] [bit] NOT NULL,
	[CoAOrder] [int] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportAnalyteLimit]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportAnalyteLimit](
	[Analyte] [nvarchar](150) NOT NULL,
	[UpperLimit] [float] NULL,
	[State] [nvarchar](2) NULL,
	[ItemType] [nvarchar](250) NULL,
	[ItemCategory] [nvarchar](150) NULL,
	[PanelType] [nvarchar](150) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportAnalytes]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportAnalytes](
	[Cas] [nvarchar](50) NOT NULL,
	[Analyte] [nvarchar](150) NOT NULL,
	[PanelType] [nvarchar](150) NOT NULL,
	[Coeff1] [float] NULL,
	[Analyte1] [nvarchar](150) NULL,
	[Coeff2] [float] NULL,
	[Analyte2] [nvarchar](150) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportcompositepanels]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportcompositepanels](
	[Name] [nvarchar](150) NOT NULL,
	[PanelName] [nvarchar](150) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportInstrumentType]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportInstrumentType](
	[InstrumentType] [nvarchar](150) NOT NULL,
	[MeasurementType] [nvarchar](150) NULL,
	[DataFolder] [nvarchar](250) NULL,
	[InstrumentFileParser] [int] NOT NULL,
	[Lab] [varchar](4) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportInstrumentTypeAnalyte]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportInstrumentTypeAnalyte](
	[Analyte] [nvarchar](150) NOT NULL,
	[AnalyteAlias] [nvarchar](150) NULL,
	[InstrumentType] [nvarchar](150) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportInstrumentTypeLoq]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportInstrumentTypeLoq](
	[Analyte] [nvarchar](150) NOT NULL,
	[Loq] [float] NULL,
	[InstrumentType] [nvarchar](150) NULL,
	[State] [varchar](2) NOT NULL,
	[ItemType] [varchar](150) NOT NULL,
	[ItemCategory] [varchar](150) NOT NULL,
	[PanelType] [nvarchar](150) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportItemCategory]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportItemCategory](
	[ItemCategory] [nvarchar](150) NOT NULL,
	[Description] [nvarchar](250) NULL,
	[ItemType] [nvarchar](150) NOT NULL,
	[Active] [bit] NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportItemType]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportItemType](
	[ItemType] [nvarchar](150) NOT NULL,
	[State] [nvarchar](2) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportPanelAnalytes]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportPanelAnalytes](
	[Analyte] [nvarchar](150) NOT NULL,
	[Panel] [nvarchar](150) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportPanels]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportPanels](
	[Name] [nvarchar](150) NOT NULL,
	[Slug] [nvarchar](150) NOT NULL,
	[PanelGroup] [nvarchar](150) NOT NULL,
	[Sop] [nvarchar](50) NOT NULL,
	[Units] [nchar](10) NULL,
	[SignificantDigits] [int] NOT NULL,
	[PanelType] [nvarchar](150) NULL,
	[DefaultExtractionVolumeMl] [float] NULL,
	[DefaultDilution] [float] NULL,
	[ScaleFactor] [int] NOT NULL,
	[InstrumentType] [nvarchar](150) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportstate]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportstate](
	[Name] [nvarchar](150) NOT NULL,
	[Abbreviation] [nvarchar](2) NOT NULL,
	[RegulationName] [nvarchar](150) NOT NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ximportStateFileFormat]    Script Date: 8/27/2020 10:05:20 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ximportStateFileFormat](
	[Analyte] [nvarchar](150) NOT NULL,
	[ReportFileFormat] [nvarchar](250) NULL,
	[ReportPercent] [bit] NULL,
	[State] [nvarchar](2) NULL,
	[ItemType] [nvarchar](150) NULL,
	[ItemCategory] [varchar](150) NULL,
	[Paneltype] [nvarchar](150) NULL
) ON [PRIMARY]
GO
