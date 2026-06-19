DECLARE @labid INT = (SELECT id FROM Lab WITH (NOLOCK) WHERE slug = 'NCTL');

update Panel set PlantSop = 'SOP-136', NonPlantSop = 'SOP-136', Units = '%' where Slug = 'NITRO' and LabId = @labid

update Panel set PlantSop = 'SOP-139', NonPlantSop = 'SOP-139', Units = '%' where Slug = 'SULF' and LabId = @labid

update Panel set PlantSop = 'SOP-148', NonPlantSop = 'SOP-148', Units = 'ppb' where Slug = 'EA' and LabId = @labid