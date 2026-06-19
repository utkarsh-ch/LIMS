-- 2300 - Ohio - Production - Inscrutable File Error - Cannabinoids - sample 159637


begin tran
-- commit
-- rollback

declare @xTargetGroup table (TargetGroupName nvarchar(150) not null, TargetGroupValue int)

delete from @xTargetGroup

Insert into @xTargetGroup (TargetGroupName, TargetGroupValue)
values
('Shake/Trim', 1),
('Flower', 2),
('Oral Admin', 3),
('Edible', 4),
('Topical', 5),
('Transdermal Patches', 6),
('Sublingual/Tincture', 7),
('Concentrate', 8),
('Bulk Kief', 9)


declare @xpotTable table (
	ItemCategory nvarchar(250) not null,
	TargetGroup nvarchar(250) not null,
	PotencyRule nvarchar(250) not null,
	PotencyTargetUnits nvarchar(250) not null,
	[State] nvarchar(250) not null)

delete from @xpotTable

insert into @xpotTable(ItemCategory, TargetGroup, PotencyRule, PotencyTargetUnits, State)
values
('Environmental','Flower','PlantRule','%','MI'),
('Gas','Concentrate','PlantRule','%','MI'),
('HEMP - Concentrate','Concentrate','PlantRule','%','MI'),
('Other','Flower','PlantRule','%','MI'),
('Plant Material Tier I (THC <23%)','Flower','PlantRule','%','OH'),
('Plant Material Tier II (THC > 23%)','Flower','PlantRule','%','OH'),
('Recalled Concentrate','Concentrate','PlantRule','%','OH'),
('Seeds','Flower','PlantRule','%','OH')

select 'Invalid ItemCategory', ItemCategory, State
from @xpotTable xpot
where xpot.ItemCategory not in (select distinct ic.name
								from ItemCategory ic 
								join ItemType it on ic.ItemTypeId = it.Id
								join State s on xpot.State = s.Abbreviation)
								

select 'Invalid PotencyTargetGroup', TargetGroup
from @xpotTable xpot
where xpot.TargetGroup not in (select targetgroup from @xTargetGroup)

select 'Invalid Rule', xpot.PotencyRule
from @xpotTable xpot
where xpot.PotencyRule not in ('PlantRule', 'NonPlantRule')

select 'Invalid State'
from @xpotTable xpot
where xpot.State not in (select Abbreviation from State)

-- Should insert the 8 items
insert into PotencyTargetGroup (ItemCategoryId, TargetGroup, PotencyRule, UnitsOfMeasure, Active, deleted, CreatedOn, ModifiedOn)
select ic.Id, xtg.TargetGroupValue, 
(case xpot.PotencyRule 
  when 'PlantRule' Then 1
  when 'NonPlantRule' then 2
end),
(case xpot.PotencyTargetUnits
  when 'Mg' Then 1
  when '%' Then 2
end),
1, 0, getutcdate(), getutcdate()
from @xpotTable xpot
join @xTargetGroup xtg on xpot.TargetGroup = xtg.TargetGroupName
join ItemCategory ic on xpot.ItemCategory = ic.Name
join ItemType it on ic.ItemTypeId = it.Id
join State s on it.StateId = s.Id
where s.Abbreviation = xpot.State

-- Every ItemCategory should have a PotencyTargetGroup, no nulls anywhere
select ic.Name as ItemCategory, it.Name as ItemType,
(Case ptg.TargetGroup 
   when 1 then 'Shake/Trim'
   when 2 then 'Flower'
   when 3 then 'Oral Admin'
   when 4 then 'Edible'
   when 5 then 'Topical'
   when 6 then 'Transdermal Patches'
   when 7 then 'Sublingual/Tincture'
   when 8 then 'Concentrate'
   when 9 then 'Bulk Kief'
end) as TargetGroup,
(Case ptg.PotencyRule
	when 1 then 'PlantRule'
	when 2 then 'NonPlantRule'
end) as PotencyRule,
(Case ptg.UnitsOfMeasure
  when 1 then 'Mg'
  when 2 then '%'
end) as PotencyTargetUnits,
s.Abbreviation
from ItemCategory ic 
left join PotencyTargetGroup ptg on ptg.ItemCategoryId = ic.Id
join ItemType it on ic.ItemTypeId = it.Id
join State s on it.StateId = s.Id

order by s.Abbreviation, ic.Name, it.Name




