begin tran

select 'Invalid TestCategory in xNeededBy', xnb.TestCategory, xnb.*
from [AZXIMPORT].XImport.dbo.xNeededBy xnb
left join NCLimsLocal.dbo.TestCategory tc on xnb.TestCategory = tc.Name
join NCLimsLocal.dbo.Lab l on xnb.Lab = l.Slug
join NCLimsLocal.dbo.State s on l.StateId = s.Id
where tc.StateId = s.Id
and tc.Id is null

select 'Invalid Lab Slug in xNeededBy', xnb.Lab, xnb.*
from [AZXIMPORT].XImport.dbo.xNeededBy xnb
left join NCLimsLocal.dbo.Lab l on xnb.Lab = l.Slug
where l.Id is null

delete from NCLimsLocal.dbo.NeededBy

insert into NCLimsLocal.dbo.NeededBy (TestCategoryId, MicroSelected, ReceivedDow, NeededByDow, NeededByTime, LabId, Active, Deleted)
select tc.Id, xnb.MicroSelected, xnb.ReceivedDow, xnb.NeededByDow, xnb.NeededByTime, l.Id, 1, 0
from [AZXIMPORT].XImport.dbo.xNeededBy xnb
join NCLimsLocal.dbo.TestCategory tc on xnb.TestCategory = tc.Name 
join NCLimsLocal.dbo.Lab l on xnb.Lab = l.Slug
join NCLimsLocal.dbo.State s on l.StateId = s.Id
where tc.StateId = s.Id

select * from NCLimsLocal.dbo.neededby

--rollback
--commit
