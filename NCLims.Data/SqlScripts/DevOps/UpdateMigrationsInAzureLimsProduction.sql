/*
Purpose: Update the migrations table in Azure NCLims Production

AFFECTS:   Azure NCLims in PRODUCTION

Author: Dudley Chapman
Date: 12/8/2020




*/

delete from AZLIMSPROD.NCLims.[dbo].[__EFMigrationsHistory]

insert into AZLIMSPROD.NCLims.[dbo].[__EFMigrationsHistory]
select * from NCLimsQALocal.[dbo].[__EFMigrationsHistory]

select * from AZLIMSPROD.NCLims.[dbo].[__EFMigrationsHistory]





