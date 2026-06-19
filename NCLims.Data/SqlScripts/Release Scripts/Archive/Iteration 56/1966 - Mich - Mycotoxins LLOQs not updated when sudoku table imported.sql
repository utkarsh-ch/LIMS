
begin tran

declare @labid int = (select id from lab where slug = 'NCTLM')
declare @instrumentTypeId int = (select id from instrumentType where labid = @labid and name = 'Shimadzu LCMSMS')

Select @labid, @instrumentTypeId

update Panel
set InstrumentTypeId = @instrumentTypeId
where labid = @labid
and slug = 'MYCO'

update InstrumentType
set DataFolder = 'ShimLcmsMs'
where id = @instrumentTypeId

update InstrumentTypeAnalyte
set InstrumentTypeId = @instrumentTypeId
where InstrumentTypeId = 9
and AnalyteAlias in 
(
'Aflatoxin-B1',
'Aflatoxin-B2',
'Aflatoxin-G1',
'Aflatoxin-G2',
'Ochratoxin A'
)

--commit
--rollback


