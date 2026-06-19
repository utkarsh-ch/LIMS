begin tran

declare @labid int = (select id from lab where slug = 'NCTL')

select an.name, acoa.*
from AnalyteCoAFormat acoa
join analyte an on acoa.AnalyteId = an.id
join lab l on acoa.labid = @labid
where an.cas = '5957-75-5'

update acoa
set CoaName = 'delta-8-Tetrahydrocannabinol (delta-8-THC)'
from AnalyteCoAFormat acoa
join analyte an on acoa.AnalyteId = an.id
join lab l on acoa.labid = @labid
where an.cas = '5957-75-5'

select an.name, acoa.*
from AnalyteCoAFormat acoa
join analyte an on acoa.AnalyteId = an.id
join lab l on acoa.labid = @labid
where an.cas = '5957-75-5'

-- commit
-- rollback

