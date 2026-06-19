USE [NCLimsQALocal]
GO

/****** Object:  View [dbo].[xExportInstrumentTypeAnalyteLOQ]    Script Date: 10/31/2022 1:53:30 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



ALTER view [dbo].[xExportInstrumentTypeAnalyteLOQ]
as

select an.Cas, 
an.Name as Analyte, 
int.Name as InstrumentType, 
ital.InstrumentLLoq,
ital.InstrumentULoq,
it.Name as ItemType,
ital.EffectiveOn,
ital.Retest,
s.Abbreviation as State
from InstrumentTypeAnalyteLoq ital
join InstrumentType int on int.Id=ital.InstrumentTypeId
join analyte an on ital.AnalyteId = an.Id
join state s on ital.stateid = s.id
left join ItemType it on ital.ItemTypeId = it.id
            
GO


