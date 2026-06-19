if exists (select * from sys.tables where name like '#miPanelanalyteIds')
   drop table #miPanelanalyteIds

begin tran
  
declare @milabid int = 1003
declare @miPanelId int = (select id from panel where labid = @miLabid and slug = 'TERPS')
declare @miStateId int = (select id from state where Abbreviation = 'MI')

declare @miInstrumentTypeId int = (select instrumenttypeid from panel where labid = @miLabid and slug = 'TERPS')

-- Gather Mich terpenes
select pa.analyteid into #miPanelanalyteIds
from panelanalyte pa 
where pa.PanelId = @miPanelId

update acf
set acf.Superscript = '(2)'
--select acf.Superscript, *
  from AnalyteCoAFormat acf
  join #miPanelanalyteIds opa on acf.AnalyteId = opa.AnalyteId
  where acf.LabId = 1003

select acf.Superscript, *
  from AnalyteCoAFormat acf
  join #miPanelanalyteIds opa on acf.AnalyteId = opa.AnalyteId
  where acf.LabId = 1003


-- rollback
--commit