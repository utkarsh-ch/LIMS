select an.cas, an.name, acoa.coaName
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')
order by acoa.coaName


update  acoa
set coaname = 'Cymene (sum of isomers)'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '535-77-3+527-84-4+99-87-6'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set coaname = 'Borneol'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '207-353-1'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set coaname = 'Nerolidol (cis + trans)'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '7212-44-4'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set coaname = 'Fenchyl Alcohol'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '2217-02-9'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set coaname = 'Citral (cis + trans)'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '5392-40-5-cis+5392-40-5-trans'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set coaname = 'Camphor'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '464-49-3'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set coaname = 'Ocimene (cis + trans)'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '13877-91-3-cis+13877-91-3-trans'
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set superscript = ' (1)'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '18172-67-3+3387-41-5' -- beta-Pinene/Sabinene
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

update  acoa
set superscript = ' (1)'
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '4221-98-1+469-61-4' -- Phellandrene/Carene
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')


delete acoa
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '99-87-6' -- rho-Cymene
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

delete acoa
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '3790-78-1' -- cis-Neroldilol
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

delete acoa
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where an.cas = '5392-40-5-cis' -- cis-Citral
and acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')

select an.cas, an.name, acoa.coaName, acoa.Superscript
from [AZLIMSQA].NCLimsQA.dbo.AnalyteCoaFormat acoa
join [AZLIMSQA].NCLimsQA.dbo.Analyte an on acoa.analyteid = an.id
where acoa.labid = (select id from [AZLIMSQA].NCLimsQA.dbo.Lab where slug = 'NCTLM')
order by acoa.coaName




