begin transaction tran1
begin try

	insert into analyte
	(Name, Computed, Cas, CreatedOn, ModifiedOn, Active, Deleted)
	values
	('Butanes', 1, 'TOTBUT', GETUTCDATE(), GETUTCDATE(), 1, 0)

	declare @analyteid int
	set @analyteId = SCOPE_IDENTITY()

	declare @labid int
	set @labid = (Select id from lab where slug = 'NCTL')

	insert into analytecoaformat
	(AnalyteId, LabId, CoAOrder, BoldStyle, createdon, modifiedon, active, deleted)
	values (@analyteId, @labid, 0, 1, GETUTCDATE(), GETUTCDATE(), 1, 0)

	declare @panelid int
	set @panelid = (select id from panel where name = 'Residual Solvents')
	select @panelid

	insert into panelanalyte 
	(analyteid, panelId, createdon, modifiedon)
	values
	(@analyteid, @panelid, getutcdate(), getutcdate())

	declare @samplePanelId int
	set @samplePanelId = (select sp.id
						  from samplepanel sp
						  join panel p on sp.panelid = p.id
						  join sample s on sp.SampleId = s.id
						  where s.LabSampleNr = 10061
						  and p.Name = 'Residual Solvents')

	--declare @analyteid int
	--set @analyteid = (select id from analyte where cas = 'TOTBUT')

	insert into samplepanelanalyte 
	(samplepanelid, analyteid, processed, active, deleted, createdon, modifiedon)
	values (@samplePanelId, @analyteid, 0, 1, 0, getutcdate(), getutcdate())


	commit transaction tran1


end try
begin catch
 rollback transaction tran1
end catch

select an.cas, an.name
, p.name as panelname
, acf.coaorder
from analyte an
join AnalyteCoAFormat acf on acf.AnalyteId = an.id

join panelanalyte pa on pa.AnalyteId = an.id
join panel p on pa.PanelId = p.id
where an.cas = 'TOTBUT'




