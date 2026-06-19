/* Deployed to Productionn 05/23/2025

select 'Invalid TestCategory in xNeededBy', xnb.TestCategory, xnb.*
from [AZXIMPORT].XImport.dbo.xNeededBy xnb
left join [AZLIMSPROD].NcLims.dbo.TestCategory tc on xnb.TestCategory = tc.Name
join [AZLIMSPROD].NcLims.dbo.Lab l on xnb.Lab = l.Slug
join [AZLIMSPROD].NcLims.dbo.State s on l.StateId = s.Id
where tc.StateId = s.Id
and tc.Id is null

select 'Invalid Lab Slug in xNeededBy', xnb.Lab, xnb.*
from [AZXIMPORT].XImport.dbo.xNeededBy xnb
left join [AZLIMSPROD].NcLims.dbo.Lab l on xnb.Lab = l.Slug
where l.Id is null

delete from [AZLIMSPROD].NcLims.dbo.NeededBy

insert into [AZLIMSPROD].NcLims.dbo.NeededBy (TestCategoryId, MicroSelected, ReceivedDow, NeededByDow, NeededByTime, LabId, Active, Deleted)
select tc.Id, xnb.MicroSelected, xnb.ReceivedDow, xnb.NeededByDow, xnb.NeededByTime, l.Id, 1, 0
from [AZXIMPORT].XImport.dbo.xNeededBy xnb
join [AZLIMSPROD].NcLims.dbo.TestCategory tc on xnb.TestCategory = tc.Name 
join [AZLIMSPROD].NcLims.dbo.Lab l on xnb.Lab = l.Slug
join [AZLIMSPROD].NcLims.dbo.State s on l.StateId = s.Id
where tc.StateId = s.Id	

*/