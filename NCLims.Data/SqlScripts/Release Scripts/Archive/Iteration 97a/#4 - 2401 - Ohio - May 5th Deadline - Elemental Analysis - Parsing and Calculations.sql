DECLARE @labid INT = (SELECT id FROM Lab WITH (NOLOCK) WHERE slug = 'NCTL');

update Panel set SignificantDigits = 3 where slug = 'EA' and LabId = @labid