
begin tran
--commit
--rollback 


select a.name, a.cas, p.slug, pa.id as paid, pa.displayorder, p.labid into #Analytes 
  from PanelAnalyte pa 
  join Panel p on pa.panelid = p.id 
  join Analyte a on pa.analyteid = a.id where p.slug = 'POT'

--select a.name, a.cas, pa.DisplayOrder 
--  from #Analytes a
--  join PanelAnalyte pa on a.paId = pa.Id

update pa set DisplayOrder =  0 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = 'TOTTHC'
update pa set DisplayOrder =  1 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '13956-29-1'
update pa set DisplayOrder =  2 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '20675-51-8'
update pa set DisplayOrder =  3 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '25654-31-3'
update pa set DisplayOrder =  4 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '521-35-7'
update pa set DisplayOrder =  5 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '39986-26-0'
update pa set DisplayOrder =  6 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '1244-58-2'
update pa set DisplayOrder =  7 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '24274-48-4'
update pa set DisplayOrder =  8 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '25555-57-1'
update pa set DisplayOrder =  9 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '5957-75-5'
update pa set DisplayOrder = 10 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '1972-08-3'
update pa set DisplayOrder = 11 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '23978-85-0'
update pa set DisplayOrder = 12 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = '28172-17-0'
update pa set DisplayOrder = 13 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = 'TOTCAN'
update pa set DisplayOrder = 14 from PanelAnalyte pa join #Analytes a on pa.Id = a.paId where a.cas = 'TOTCBD'

update spa 
   set spa.DisplayOrder = pa.DisplayOrder
--select a.Name, pa.DisplayOrder
  from SamplePanelAnalyte spa
   join PanelAnalyte pa on spa.AnalyteId = pa.AnalyteId
 join Panel p on pa.panelid = p.id 
  join Analyte a on pa.analyteid = a.id where p.slug = 'POT'

select distinct a.Name, spa.DisplayOrder, pa.DisplayOrder
  from PanelAnalyte pa
  join SamplePanelAnalyte spa on spa.AnalyteId = pa.AnalyteId
  join Panel p on pa.panelid = p.id 
  join Analyte a on pa.analyteid = a.id where p.slug = 'POT'

--select a.name, a.cas, pa.DisplayOrder 
--  from #Analytes a
--  join PanelAnalyte pa on a.paId = pa.Id
--  order by DisplayOrder

drop table #Analytes

 /*

 0 Total THC			TOTTHC
 1 CBD					13956-29-1
 2 CBC					20675-51-8
 3 CBG					25654-31-3
 4 CBN					521-35-7
 5 THCV					28172-17-0
 6 CBDa					1244-58-2
 7 CBDV					24274-48-4
 8 CBGa					25555-57-1
 9 delta8-THC			5957-75-5
10 delta9-THC			1972-08-3
11 THCa					23978-85-0
12 THCVa				28172-17-0
13 Total Cannabinoids	TOTCAN
14 Total CBD			TOTCBD

Total THC
CBD
CBC
CBG
CBN
THCv





*/