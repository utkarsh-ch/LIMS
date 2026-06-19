begin tran

select an.cas, an.name, acoa.*
from AnalyteCoaFormat acoa
join analyte an on acoa.analyteid = an.id
join lab l on acoa.labid = l.id
where l.slug = 'NCTL' -- Ohio
and an.cas = '108-88-3' -- Toluene
order by an.name

delete acoa
--select an.cas, an.name, acoa.*
from AnalyteCoaFormat acoa
join analyte an on acoa.analyteid = an.id
join lab l on acoa.labid = l.id
where l.slug = 'NCTL' -- Ohio
and an.cas = '108-88-3' -- Toluene

select an.cas, an.name, acoa.*
from AnalyteCoaFormat acoa
join analyte an on acoa.analyteid = an.id
join lab l on acoa.labid = l.id
where l.slug = 'NCTL' -- Ohio
and an.cas = '108-88-3' -- Toluene
order by an.name


--rollback
--commit


