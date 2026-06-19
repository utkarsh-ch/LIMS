
/* Script was run as hotfix on QA and Production 

begin tran

update al
set al.UpperLimit = 0.0
--select an.cas, an.name
from analytelimit al
join analyte an on al.AnalyteId = an.id
join state s on al.stateid = s.id
where s.Abbreviation = 'OH'
and an.cas = '149877-41-8'

update al
set al.UpperLimit = 0.2
--select an.cas, an.name
from analytelimit al
join analyte an on al.AnalyteId = an.id
join state s on al.stateid = s.id
where s.Abbreviation = 'OH'
and an.cas = '168316-95-8'

select an.cas, an.name, al.UpperLimit
from analytelimit al
join analyte an on al.AnalyteId = an.id
join state s on al.stateid = s.id
where s.Abbreviation = 'OH'
and an.cas = '149877-41-8'


select an.cas, an.name, al.UpperLimit
from analytelimit al
join analyte an on al.AnalyteId = an.id
join state s on al.stateid = s.id
where s.Abbreviation = 'OH'
and an.cas = '168316-95-8'

-- commit
-- rollback

*/
