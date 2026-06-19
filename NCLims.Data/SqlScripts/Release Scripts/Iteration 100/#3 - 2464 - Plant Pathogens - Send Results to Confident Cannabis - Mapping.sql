UPDATE Analyte
SET CcCompoundName = CASE Cas
    WHEN 'HLVD' THEN 'hop_latent_viroid'
    WHEN 'LETTCHLOR' THEN 'lettuce_chlorosis_virus'
    WHEN 'CANNCRYPT' THEN 'cannabis_cryptic_virus'
    WHEN 'TOBACCOMOSAIC' THEN 'tobacco_mosaic_virus'
    WHEN 'PHYTOPHTHORA' THEN 'phytophthora'
    WHEN 'RSOLANI' THEN ''
    WHEN 'PANFUSARIUM' THEN ''
    WHEN 'FUSARIUMOXYSPORUM' THEN 'fusarium_oxysporum'
    WHEN 'POWDERYMILDEW' THEN 'powdery_mildew'
    WHEN 'BOTRYTIS' THEN 'botrytis_spp'
    WHEN 'PANPYTHIUM' THEN 'pythium'
    WHEN 'RUSSETMITES' THEN 'russet_mites'
    ELSE CcCompoundName
END
WHERE Cas IN (
    'HLVD', 'LETTCHLOR', 'CANNCRYPT', 'TOBACCOMOSAIC', 'PHYTOPHTHORA', 
    'RSOLANI', 'PANFUSARIUM', 'FUSARIUMOXYSPORUM', 'POWDERYMILDEW', 
    'BOTRYTIS', 'PANPYTHIUM', 'RUSSETMITES'
);
