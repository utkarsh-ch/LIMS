

select  
s.id as SampleId,
sp.id as SamplePanelId,
p.Name as SamplePanelName,
pg.Name as PanelGroupName,
ic.Name as ItemCategoryName,
it.Name as ItemTypeName,
Replicates = (select top 1 count(1) from ReplicateResult where SamplePanelAnalyteId = sp.id),
(case (ABS(CHECKSUM(NewId())) % 5) when 0 then 1 else 0 end) as Rush,
0 as ManifestSampleTypeId
into #arbuilder
from samplepanel sp
join sample s on sp.sampleid = s.id
join panel p on sp.panelid = p.id
join ItemCategory ic on s.ItemCategoryId = ic.id
join ItemType it on ic.ItemTypeId = it.Id
join PanelGroup pg on p.PanelGroupId = pg.id
where 0 < (select count(1)
        from samplepanelanalyte spa
		where spa.samplepanelid = sp.id
		and spa.AverageResult is not null)
and s.labid = 1001
order by s.id desc



delete from #arbuilder
where Replicates = 0



declare @firstSampleTypeId int
declare @lastSampleTypeId int
declare @numSampleTypeIds int
declare @flowerSampleTypeId int

set @firstSampleTypeId = (select top 1 id from ManifestSampleType where labid = 1001 order by id)
set @firstSampleTypeId = @firstSampleTypeId + 1 -- Avoid Flower
set @lastSampleTypeId = (select top 1 id from ManifestSampleType where labid = 1001 order by id desc)
set @numSampleTypeIds = @lastSampleTypeId - @firstSampleTypeId + 1

select @firstSampleTypeId, @lastSampleTypeId, @numSampleTypeIds

select distinct(sampleid), ABS(CHECKSUM(NewId())) % (@numSampleTypeIds + 1) + @firstSampleTypeId as SampleTypeId
into #distinctSamples
from #arbuilder



update ab
set ab.ManifestSampleTypeId = ds.SampleTypeId
from #arbuilder ab
join #distinctSamples ds on ab.sampleId = ds.sampleid

update ab
set ab.ManifestSampleTypeId = (select id from ManifestSampleType where name = 'Flower')
from #arbuilder ab
where ab.ItemTypeName = 'Plant'

select * from #arbuilder
select * from #distinctSamples

delete from [AZXIMPORT].XImport.dbo.xAssayRequest

insert into [AZXIMPORT].XImport.dbo.xAssayRequest (ManifestSampleType, NeededBy, NumberofReplicates, Reason, Rush, SamplePanelId)
select top 5000 mst.Name, '1/1/2020', Replicates, 'From Manifest', Rush, SamplePanelId
from #arbuilder ar
join ManifestSampleType mst on ar.ManifestSampleTypeId = mst.Id


 drop table #arbuilder 
 drop table #distinctSamples





