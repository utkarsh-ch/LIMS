--select *
--from analytelimit al
--join analyte an on al.AnalyteId = an.id
--where an.cas = '67-64-1'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '67-64-1'

update al
set upperlimit = 2
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '71-43-2'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '64-17-5'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '142-82-5'

update al
set upperlimit = 290
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '110-54-3'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '75-28-5'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '67-63-0'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '106-97-8'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '109-66-0'

update al
set upperlimit = 5000
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '74-98-6'

update al
set upperlimit = 890
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '108-88-3'

update al
set upperlimit = 2170
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '1330-20-7'

update al
set upperlimit = 2170
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '179601-23-1'

update al
set upperlimit = 2170
--select al.*
from analytelimit al
join analyte an on al.AnalyteId = an.id
where al.stateid = 2
and an.cas = '95-47-6'



