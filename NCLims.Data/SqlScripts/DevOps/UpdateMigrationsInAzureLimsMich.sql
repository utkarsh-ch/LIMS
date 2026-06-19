/*
Purpose: Update the migrations table in Azure NCLimsMich

AFFECTS:   Azure NCLimsMich 

Author: Dudley Chapman
Date: 1/28/2020




*/

delete from AZLIMSMICH.NCLimsMich.[dbo].[__EFMigrationsHistory]

insert into AZLIMSMICH.NCLimsMich.[dbo].[__EFMigrationsHistory]
select * from NCLimsMichLocal.[dbo].[__EFMigrationsHistory]

select * from AZLIMSMICH.NCLimsMich.[dbo].__EFMigrationsHistory





