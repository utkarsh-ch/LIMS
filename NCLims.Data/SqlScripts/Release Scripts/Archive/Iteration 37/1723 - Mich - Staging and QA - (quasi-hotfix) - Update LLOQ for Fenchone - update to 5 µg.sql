begin tran

declare @stateId int = (select Id from State where Abbreviation='MI')

declare @analyteId int = (select Id from Analyte where name = 'Fenchone')

update InstrumentTypeAnalyteLoq
set InstrumentLLoq=5.0
where StateId=@stateId and AnalyteId=@analyteId

--Rollback
--Commit