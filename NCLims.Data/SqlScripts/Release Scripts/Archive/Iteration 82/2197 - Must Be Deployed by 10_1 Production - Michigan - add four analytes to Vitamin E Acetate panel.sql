-- 2197 [Must Be Deployed by 10/1] Production - Michigan - add four analytes to Vitamin E Acetate "panel"


begin tran

--commit
--rollback

insert into Analyte (Active, Deleted, Name, Computed, CreatedOn, ModifiedOn, Cas)
values
(1, 0, 'Glycerol tricapronate (C6)', 0, getutcdate(), getutcdate(), '621-70-5'),
(1, 0, 'Glycerol tricaprylate (C8)', 0, getutcdate(), getutcdate(), '538-23-8'),
(1, 0, 'Glycerol tricaprate (C10)', 0, getutcdate(), getutcdate(), '621-71-6'),
(1, 0, 'Glycerol trilaurate (C12)', 0, getutcdate(), getutcdate(), '538-24-9')


update p
set p.Name = 'Vitamin E Acetate and MCT Oil'
--select p.*
from panel p
join lab l on p.labid = l.Id
where p.Slug = 'VEA'
and l.Slug = 'NCTLM'


insert into panelanalyte (PanelId, AnalyteId, CreatedOn, ModifiedOn, ComputeReplicate, EffectiveEndDate, EffectiveStartDate, 
Active, Deleted, ForceLoqsToNull, ForceManualPresenceToFalse, ComputeAggregate)
select 
(select p.id 
 from panel p
 join lab l on p.labid = l.Id
 where p.slug = 'VEA' 
 and l.Slug = 'NCTLM'),
an.Id, getutcdate(), getutcdate(), 0, '1/1/9999', '1/1/2000', 1, 0, 0, 0, 0
from analyte an 
where an.Cas in ('621-70-5', '538-23-8', '621-71-6', '538-24-9')

insert into InstrumentTypeAnalyte (AnalyteId, InstrumentTypeId, AnalyteAlias, CreatedOn, ModifiedOn)
values
((Select Id from analyte where cas = '621-70-5'),
(Select it.Id
  from instrumentType it
  join lab l on it.LabId = l.Id
  where it.Name = 'Shimadzu LCMS'
  and l.Slug = 'NCTLM'),
'Glycerol tricapronate (C6)',
getutcdate(),
getutcdate()),

((Select Id from analyte where cas = '538-23-8'),
(Select it.Id 
  from instrumentType it
  join lab l on it.LabId = l.Id
  where it.Name = 'Shimadzu LCMS'
  and l.Slug = 'NCTLM'),
'Glycerol tricaprylate (C8)',
getutcdate(),
getutcdate()),

((Select Id from analyte where cas = '621-71-6'),
(Select it.Id 
  from instrumentType it
  join lab l on it.LabId = l.Id
  where it.Name = 'Shimadzu LCMS'
  and l.Slug = 'NCTLM'),
'Glycerol tricaprate (C10)',
getutcdate(),
getutcdate()),

((Select Id from analyte where cas = '538-24-9'),
(Select it.Id
  from instrumentType it
  join lab l on it.LabId = l.Id
  where it.Name = 'Shimadzu LCMS'
  and l.Slug = 'NCTLM'),
'Glycerol trilaurate (C12)',
getutcdate(),
getutcdate())

-- This is commented out until we figure out why sending these to CC gives us an error.
-- CC claims we are sending these as solvents because the CC category field is "miscellaneous".

--update analyte
--set CcCompoundName = 'glycerol_tricapronate'
--where cas = '621-70-5'

--update analyte
--set CcCompoundName = 'glycerol_tricaprylate'
--where cas = '538-23-8'

--update analyte
--set CcCompoundName = 'glycerol_tricaprate'
--where cas = '621-71-6'

--update analyte
--set CcCompoundName = 'glycerol_trilaurate'
--where cas = '538-24-9'


--commit
--rollback

