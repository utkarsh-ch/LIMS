/*-------------------------- Release Notes -------------------------------
 - This script takes a few minutes to run.
 - After this script has run, also run the unit test called
    NCLims.Data.Tests.SamplePanelAnalyteConstituentGenerator.cs
	to backfill the SamplePanelAnalyteConstituents table.  

	It will take about 6 hours or so when running it across the internet to an Azure DB.

*/

-- Transactions only work when you are running this on your local DB.  They won't work across multiple Azure DBs.
--begin tran

select 'lab is not in target', xcpa.lab
from [AZXIMPORT].ximport.dbo.xComputedPanelAnalyte xcpa
where xcpa.lab not in (select slug from NCLimsQALocal.dbo.Lab)

select 'analyte is not in target', xcpa.ComputedCas, xcpa.ComputedName, xcpa.lab
from [AZXIMPORT].ximport.dbo.xComputedPanelAnalyte xcpa
where (xcpa.ComputedCas COLLATE SQL_Latin1_General_CP1_CS_AS) not in 
	(select an.cas 
		from NCLimsQALocal.dbo.PanelAnalyte pa
		join NCLimsQALocal.dbo.Analyte an on pa.AnalyteId = an.Id
		join NCLimsQALocal.dbo.Panel p on pa.panelid = p.id
		join NCLimsQALocal.dbo.Lab l on p.labid = l.id
		where l.slug = xcpa.lab
	)
	and xcpa.Exclude = 0

update NCLimsQALocal.dbo.PanelAnalyte
set ComputeReplicate = 0,
ComputeAggregate = 0

update pa
set pa.ComputeReplicate = xcpa.ComputeReplicate,
pa.ComputeAggregate = xcpa.ComputeAggregate
--select an.cas, xcpa.*
from NCLimsQALocal.dbo.PanelAnalyte pa
		join NCLimsQALocal.dbo.Analyte an on pa.AnalyteId = an.Id
		join NCLimsQALocal.dbo.Panel p on pa.panelid = p.id
		join NCLimsQALocal.dbo.Lab l on p.labid = l.id
		join [AZXIMPORT].ximport.dbo.xComputedPanelAnalyte xcpa on xcpa.ComputedCas = an.cas and xcpa.Panel = p.Name
		where l.slug = xcpa.lab
		and xcpa.Exclude = 0
		
delete from NCLimsQALocal.dbo.PanelAnalyteConstituent

insert into NCLimsQALocal.dbo.PanelAnalyteConstituent (ComputedPanelAnalyteId, ConstituentPanelAnalyteId, Weighting, EffectiveStartDate, EffectiveEndDate, Active, deleted)
select distinct comppa.id, conspa.id, xcpa.weight, xcpa.EffectiveStartDate, xcpa.EffectiveEndDate, 1, 0
--select distinct p.name as PanelName, compan.cas as ComputedCas, compan.name as ComputedName, consan.cas as ConstituentCas, consan.name as ConstituentName, l.slug 
from [AZXIMPORT].ximport.dbo.xPanelAnalyteConstituent xcpa
join NCLimsQALocal.dbo.Analyte compan on xcpa.ComputedCas = compan.cas
join NCLimsQALocal.dbo.PanelAnalyte comppa on comppa.AnalyteId = compan.id

join NCLimsQALocal.dbo.Analyte consan on xcpa.ConstituentCas = consan.cas
join NCLimsQALocal.dbo.PanelAnalyte conspa on conspa.AnalyteId = consan.id
join NCLimsQALocal.dbo.Panel p on comppa.panelid = p.id and conspa.panelId = p.id
join NCLimsQALocal.dbo.Lab l on p.labid = l.id
where charindex(l.slug, xcpa.lab) > 0
and xcpa.Exclude = 0
--order by l.slug, p.name, compan.name, consan.name

-- rollback
-- commit



