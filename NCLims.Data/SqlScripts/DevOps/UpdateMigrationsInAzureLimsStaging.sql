/*
Purpose: Update the migrations table in Azure NCLims Production

AFFECTS:   Azure NCLims in PRODUCTION

Author: Dudley Chapman
Date: 12/8/2020




*/

delete from AZLIMSSTAGING.NCLimsStaging.[dbo].[__EFMigrationsHistory]

insert into AZLIMSSTAGING.NCLimsStaging.[dbo].[__EFMigrationsHistory]
select * from NCLimsQALocal.[dbo].[__EFMigrationsHistory]

select * from AZLIMSSTAGING.NCLimsStaging.[dbo].[__EFMigrationsHistory]





