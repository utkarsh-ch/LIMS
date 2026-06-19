
begin tran

select p.Name, sp.*
from samplepanel sp
join panel p on sp.panelid = p.id
where sp.NonPlantSop is null
order by createdon

update sp
set sp.LimitUnits = p.LimitUnits,
sp.MeasuredUnits = p.MeasuredUnits,
sp.NonPlantSop = p.NonPlantSop,
sp.PlantSop = p.PlantSop,
sp.ScaleFactor = p.ScaleFactor,
sp.Units = p.Units
from samplepanel sp
join panel p on sp.panelid = p.id
where sp.NonPlantSop is null
and p.Slug = 'TERPS'
--order by createdon 

select p.Name, sp.*
from samplepanel sp
join panel p on sp.panelid = p.id
where sp.NonPlantSop is null
and p.Slug = 'TERPS'
order by createdon

-- commit
-- rollback



