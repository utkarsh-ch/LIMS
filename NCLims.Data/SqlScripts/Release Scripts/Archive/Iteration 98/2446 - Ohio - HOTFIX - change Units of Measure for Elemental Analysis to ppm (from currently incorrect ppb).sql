-- Deployed to Productionn 05/22/2025

--DECLARE @labid INT = (SELECT id FROM Lab WITH (NOLOCK) WHERE slug = 'NCTL');

--update Panel set Units = 'ppm' where Slug = 'EA' and LabId = @labid