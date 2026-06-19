select a.Cas, a.Name, acf.CoaName
  from Analyte a
  join AnalyteCoAFormat acf on acf.AnalyteId = a.Id
 where name = 'beta-Pinene/Sabinene'
    or name = 'Phellandrene/Carene'

begin tran

update acf
set CoaName = 'beta-Pinene' 
  from Analyte a
  join AnalyteCoAFormat acf on acf.AnalyteId = a.Id
 where Cas = '18172-67-3+3387-41-5' --beta-Pinene/Sabinene

update acf
set CoaName = 'Carene' 
  from Analyte a
  join AnalyteCoAFormat acf on acf.AnalyteId = a.Id
 where Cas = '4221-98-1+469-61-4' --Phellandrene/Carene
 
select a.Cas, a.Name, acf.CoaName
  from Analyte a
  join AnalyteCoAFormat acf on acf.AnalyteId = a.Id
 where name = 'beta-Pinene/Sabinene'
    or name = 'Phellandrene/Carene'
    
--rollback
--commit