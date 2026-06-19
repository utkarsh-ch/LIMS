---------------- Iteration 12 Update Scripts -----------------------------------

-----------------  Turn off Qualitative First Workflow for Vitamin E Acetate -------------

declare @labid int
set @labid = (select id from lab where slug = 'NCTLM')

update panel
set QualitativeFirst = 0
where Slug = 'VEA'
and Labid = @labid

----------------------------------------------------------------------------

----------------------------------- Repair some VEA samples that were run under Qualitative First --------------------------

update rr
set rr.InstrumentFileType = 1
from replicateresult rr
join samplepanelanalyte spa on rr.SamplePanelAnalyteId = spa.id
join samplepanel sp on spa.SamplePanelId = sp.id
join panel p on sp.panelid = p.id
join sample s on sp.SampleId = s.id
where p.slug = 'VEA'
and rr.InstrumentFileType = 6


