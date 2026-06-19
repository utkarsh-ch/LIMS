 begin tran

 select Id, Cas, Name, CcCompoundName from Analyte where Cas in ('TOTCBD', 'TOTTHC','TOTCAN')

 update Analyte set CcCompoundName = 'external_cbd_total' where Cas = 'TOTCBD'
 update Analyte set CcCompoundName = 'external_thc_total' where Cas = 'TOTTHC'
 update Analyte set CcCompoundName = 'external_cannabinoid_total' where Cas = 'TOTCAN'

 select Id, Cas, Name, CcCompoundName from Analyte where Cas in ('TOTCBD', 'TOTTHC','TOTCAN')

--rollback
--commit
