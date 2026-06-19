0----------------------------------------- PrepBatch SOP ----------------------------------------------

select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,

bsop.MaxSamplesPerBatch, bsop.DefaultExtractionVolumeMl, bsop.DefaultInjectionVolumeUl, 
bsop.MinWeightG,
bsop.MaxWeightG,
l.slug as Lab
from BatchSop bsop
join Lab l on bsop.LabId = l.id
where bsop.disc = 'prep'
order by sop

---------------------------------------- Purchased Reagents Per Sop --------------------------------------
select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,
lat.Name as LabAsset,
lat.Specification,
l.Slug as Lab
from SopField sopf
join LabAssetType lat on sopf.LabAssetTypeId = lat.Id
join BatchSop bsop on sopf.BatchSopId = bsop.id
join Lab l on lat.LabId = l.Id
where lat.AssetType = 'PurchasedReagent'
order by bsop.Sop, LabAsset

---------------------------------  Prepared Reagents Per Sop --------------------------

select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,
lat.Name as LabAsset,
lat.Specification,
l.Slug as Lab
from SopField sopf
join LabAssetType lat on sopf.LabAssetTypeId = lat.Id
join BatchSop bsop on sopf.BatchSopId = bsop.id
join Lab l on lat.LabId = l.Id
where lat.AssetType = 'PreparedReagent'
order by bsop.Sop, LabAsset

------------------------ Durable Assets Per Sop -----------------------------------------------

select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,
lat.Name as LabAsset,
lat.Specification,
l.Slug as Lab
from SopField sopf
join LabAssetType lat on sopf.LabAssetTypeId = lat.Id
join BatchSop bsop on sopf.BatchSopId = bsop.id
join Lab l on lat.LabId = l.Id
where lat.AssetType = 'DurableAsset'
order by bsop.Sop, LabAsset

--------------------------------------------- Roles Per Sop -------------------------------------

select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,
aspRole.Name as [Role],
l.Slug as Lab
from SopField sopf
join AspNetRoles aspRole on sopf.ApplicationRoleId = aspRole.Id
join BatchSop bsop on sopf.BatchSopId = bsop.Id
join Lab l on bsop.LabId = l.Id
where sopf.ApplicationRoleId is not null
order by bsop.Sop, [Role]

----------------------------------- Control Samples Per Sop ----------------------------

select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,
sopCtl.TypeName,
sopCtl.Description,
sopCtl.SopBatchPositionType,
(case sopCtl.Disc 
  when 'ctl' then 'Control'
  when 'dupCtl' then 'Duplicate'
end) as ControlType,
sopCtl.ControlSampleOrder,
sopCtl.SampleWeightRequired,
sopCtl.AliquotInfoRequired,
l.Slug as Lab
from PrepBatchSopControlSample sopCtl
join BatchSop bsop on sopCtl.PrepBatchSopId = bsop.Id
join Lab l on bsop.LabId = l.Id
order by bsop.Sop, ControlSampleOrder

--------------------------------------------------------- Procedures by Sop  --------------------------------------------------

select bsop.Name, bsop.Sop, bsop.Version, 
(select top 1 mst.Name
   from ManifestSampleTypePrepBatchSop mstpb
   join ManifestSampleType mst on mstpb.ManifestSampleTypeId = mst.id
   where mstpb.PrepBatchSopId = bsop.Id) as TypicalSampleType,
p.ProcedureName,
pitem.IndentLevel,
pitem.ItemNumber,
pitem.[Text]
from SopProcedureItem pitem
join SopProcedure p on pitem.SopProcedureId = p.Id
join BatchSop bsop on p.BatchSopId = bsop.Id
join Lab l on bsop.LabId = l.Id
order by bsop.Sop, pitem.[Order]
















