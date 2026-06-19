declare @labid int
set @labid = (select id from lab where slug = 'NCTL')

update panel
set scalefactor = 1
where labid = @labid

update panel
set scalefactor = 1000
where labid = @labid
and name = 'Pesticides'

update panel
set scalefactor = 1000
where labid = @labid
and name = 'Mycotoxins'

update panel
set scalefactor = 1000
where labid = @labid
and name = 'Pesticides'

update panel
set scalefactor = 1000
where labid = @labid
and name = 'Residual Solvents'

----------------------------------------------

update panel
set measuredunits = 'ppb',
units = 'ppm'
where labid = @labid
and name = 'Pesticides'

update panel
set measuredunits = 'ppb',
units = 'ppm'
where labid = @labid
and name = 'Mycotoxins'

update panel
set measuredunits = 'ug',
units = 'ug/g'
where labid = @labid
and name = 'Residual Solvents'

update panel
set measuredunits = 'mg/L',
units = 'mg/g'
where labid = @labid
and name = 'Terpenes'

update panel
set measuredunits = 'ppb',
units = 'ppm'
where labid = @labid
and name = 'Heavy Metals'


select name, MeasuredUnits, units as ReportedUnits, ScaleFactor
from panel
where labid = @labid

