/*
Purpose: Update the migrations table in Azure NCLimsMich

AFFECTS:   Azure NCLimsMich 

Author: Dudley Chapman
Date: 1/28/2020




*/

delete from AZLIMSFEATURE.NCLimsFeature.[dbo].[__EFMigrationsHistory]

insert into AZLIMSFEATURE.NCLimsFeature.[dbo].[__EFMigrationsHistory]
select * from NCLimsFeatureLocal.[dbo].[__EFMigrationsHistory]

select * from AZLIMSFEATURE.NCLimsFeature.[dbo].__EFMigrationsHistory





