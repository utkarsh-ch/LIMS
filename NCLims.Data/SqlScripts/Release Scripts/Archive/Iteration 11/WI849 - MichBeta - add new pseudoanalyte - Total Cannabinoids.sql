declare @labid int
set @labid = (select id from lab where slug = 'NCTLM')

insert into analyte
(active, deleted, cas, name, computed)
values
(1, 0, 'TOTCAN', 'Total Cannabinoids', 1)

insert into analytecoaformat
(active, deleted, analyteid, coaname, coaorder, boldstyle, labid)
values
(
1, 0,
(select id from analyte where cas = 'TOTCAN'),
null, 140, 0, @labid
)

insert into panelanalyte
(panelId, analyteid, computed)
values
(
(select id from panel where name = 'Cannabinoids Flower' and labid = @labid),
(select id from analyte where cas = 'TOTCAN'),
1
)

insert into panelanalyte
(panelId, analyteid, computed)
values
(
(select id from panel where name = 'Cannabinoids PP' and labid = @labid),
(select id from analyte where cas = 'TOTCAN'),
1
)

