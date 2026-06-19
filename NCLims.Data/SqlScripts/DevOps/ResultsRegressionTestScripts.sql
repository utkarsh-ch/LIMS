----alter view [test].[RegressionResultsView] as
--create view [test].[RegressionResultsView] as
--select l.Slug as Lab, s.LabSampleNr, p.Name as Panel, an.Name as Analyte, 
--pf.PropertyName, pf.ArchivedValue, pf.LiveValue, rsp.Fault, rsp.ReArchive, 
--pf.ModifiedOn as ComparedOn, spa.CreatedOn as SpaCreatedOn, spa.*
--from [test].[RegressionSamplePanelAnalytePropertyFailure] pf
--join [test].[RegressionSamplePanelAnalyte] rspa on pf.RegressionSamplePanelAnalyteId = rspa.Id
--join [test].[RegressionSamplePanel] rsp on rspa.RegressionSamplePanelId = rsp.Id
--join SamplePanelAnalyte spa on rspa.SamplePanelAnalyteId = spa.Id
--join Analyte an on spa.AnalyteId = an.Id
--join SamplePanel sp on spa.SamplePanelId = sp.Id
--join Sample s on sp.SampleId = s.Id
--join Lab l on s.labId = l.Id
--join Panel p on sp.panelId = p.Id

------------------ View Regression Results
select * from test.RegressionResultsView
order by LabSampleNr, Panel, Analyte

----------------- Distinct LabSampleNr Results -----------------------
select distinct LabSampleNr from test.RegressionResultsView

------------------- Force Rearchive of Sample Panels with Property Failures.
update rsp
set rsp.ReArchive = 1
--select *
from [test].[RegressionSamplePanel] rsp
join [test].[RegressionResultsView] rrs on rsp.SamplePanelId = rrs.SamplePanelId

------------------- Force ReAnalysis of Sample Panels with Property Failures.
update rsp
set rsp.ReAnalyze = 1
--select *
from [test].[RegressionSamplePanel] rsp
join [test].[RegressionResultsView] rrs on rsp.SamplePanelId = rrs.SamplePanelId

------------------- Force ReCompare of Sample Panels with Property Failures.
update rsp
set rsp.ReCompare = 1
--select *
from [test].[RegressionSamplePanel] rsp
join [test].[RegressionResultsView] rrs on rsp.SamplePanelId = rrs.SamplePanelId

------------------- Delete All RegressionTest Tables Except BlackWhite List -----------------------------
delete [test].[RegressionSamplePanelMetrcCsv]
delete [test].[RegressionSamplePanelAnalytePropertyFailure]
delete [test].[RegressionSamplePanelAnalyte]
delete [test].[RegressionSamplePanel]

--------------------Delete BlackWhiteList --------------------------------
delete [test].[RegressionSamplePanelBlackWhiteList]





