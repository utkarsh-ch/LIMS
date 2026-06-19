update AnalyteStateFileFormat
 set itemtypeid = (select id from ItemType where name = 'Plant'),
 reportpercent = 1
where analyteid in (43, 44)

insert into AnalyteStateFileFormat
(analyteid, itemtypeid, reportfileformat, reportpercent, stateid, active, deleted, createdon, modifiedon)
select 
43, 2, asf.ReportFileFormat, 0, 2, 1, 0, getutcdate(), getutcdate()
from AnalyteStateFileFormat asf
where asf.id = 128

insert into AnalyteStateFileFormat
(analyteid, itemtypeid, reportfileformat, reportpercent, stateid, active, deleted, createdon, modifiedon)
select 
44, 2, asf.ReportFileFormat, 0, 2, 1, 0, getutcdate(), getutcdate()
from AnalyteStateFileFormat asf
where asf.id = 129

update AnalyteStateFileFormat
set ReportFileFormat = '[!date!],[!metrcid!],Piperonyl butoxide,[!value!],[!passfail!],[!notes!]'
where id = 144


select * from AnalyteStateFileFormat






