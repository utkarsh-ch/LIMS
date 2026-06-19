select p.Slug, p.Name, p.LabId, a.Cas,a.Id, a.Name, a.CcCompoundName, acf.Id, acf.CoaName, acf.Id, acf.LabId
  from Analyte a
  left join PanelAnalyte pa on pa.AnalyteId = a.Id
  left join Panel p on pa.PanelId = p.Id
  left join AnalyteCoAFormat acf on acf.AnalyteId = a.Id and p.LabId = acf.LabId
-- where pa.AnalyteId in (221)
  where a.Cas in (
'10458-14-7',
'106-22-9',
'112-14-1',
'113-48-4a',
'113-48-4b',
'116-26-7',
'80-57-9',
'18309-28-9',
'13877-91-3-cis',
'13877-91-3-cis+13877-91-3-trans',
'13877-91-3-trans',
'14073-97-3',
'14073-97-3+10458-14-7',
'18172-67-3+3387-41-5',
'18794-84-8',
'2244-16-8',
'25402-06-6',
'4221-98-1+469-61-4',
'4466-14-2',
'4674-50-4',
'499-75-2',
'527-84-4',
'535-77-3',
'535-77-3+527-84-4+99-87-6',
'5392-40-5-cis',
'5392-40-5-cis+5392-40-5-trans',
'5392-40-5-trans',
'546-80-5',
'54774-45-7',
'562-74-3',
'638-36-8 ',
'65195-55-3',
'65195-56-4',
'68359-37-5a',
'68359-37-5b',
'68359-37-5c',
'79-29-8 +107-83-5',
'89-81-6',
'89-83-8'
  )

begin tran
 update analyte set CcCompoundName = '' where Cas = '10458-14-7' --D-Isomenthone
 update analyte set CcCompoundName = 'citronellol' where Cas = '106-22-9' -- Citronellol
 update analyte set CcCompoundName = '' where Cas = '112-14-1' -- Octyl acetate
 update analyte set CcCompoundName = '' where Cas = '113-48-4a' -- MGK-264 1
 update analyte set CcCompoundName = '' where Cas = '113-48-4b' -- MGK-264 2
 update analyte set CcCompoundName = '' where Cas = '116-26-7' -- Safranal
 update analyte set CcCompoundName = '' where Cas = '80-57-9' -- Verbenone <(-)->
 update analyte set CcCompoundName = '' where Cas = '18309-28-9' -- Isomenthone <D->
 update analyte set CcCompoundName = '' where Cas = '13877-91-3-cis' -- cis-Ocimene
 update analyte set CcCompoundName = 'ocimene' where Cas = '13877-91-3-cis+13877-91-3-trans' -- Ocimeme
 update analyte set CcCompoundName = '' where Cas = '13877-91-3-trans' -- trans-Ocimene
 update analyte set CcCompoundName = '' where Cas = '14073-97-3' -- L-Menthone
 update analyte set CcCompoundName = '' where Cas = '14073-97-3+10458-14-7' -- Menthone
 update analyte set CcCompoundName = 'beta_pinene' where Cas = '18172-67-3+3387-41-5' -- beta-Pinene/Sabinene
 update analyte set CcCompoundName = 'farnesene' where Cas = '18794-84-8' -- trans-B-Farnesene
 update analyte set CcCompoundName = '' where Cas = '2244-16-8' -- Carvone
 update analyte set CcCompoundName = 'cinerin_1' where Cas = '25402-06-6' -- Cinerin 1
 update analyte set CcCompoundName = 'delta_3_carene' where Cas = '4221-98-1+469-61-4' -- Phellandrene/Carene
 update analyte set CcCompoundName = 'jasmolin_1' where Cas = '4466-14-2' -- Jasmolin 1
 update analyte set CcCompoundName = '' where Cas = '4674-50-4' -- Nootkatone <(+)->
 update analyte set CcCompoundName = 'carvacrol' where Cas = '499-75-2' -- Carvacrol
 update analyte set CcCompoundName = '' where Cas = '527-84-4' -- o-Cymene
 update analyte set CcCompoundName = '' where Cas = '535-77-3' -- m-Cymene
 update analyte set CcCompoundName = 'ro_cymene' where Cas = '535-77-3+527-84-4+99-87-6' -- Cymene
 update analyte set CcCompoundName = '' where Cas = '5392-40-5-cis' -- cis-Citral
 update analyte set CcCompoundName = 'citral' where Cas = '5392-40-5-cis+5392-40-5-trans' -- Citral
 update analyte set CcCompoundName = '' where Cas = '5392-40-5-trans' -- trans-Citral
 update analyte set CcCompoundName = 'thujone' where Cas = '546-80-5' -- alpha-Thujone
 update analyte set CcCompoundName = 'cis_permethrin' where Cas = '54774-45-7' -- cis-permethrin
 update analyte set CcCompoundName = 'terpinen_4_ol' where Cas = '562-74-3' -- Terpinen-4-ol
 update analyte set CcCompoundName = 'phytane' where Cas = '638-36-8 ' -- Phytane
 update analyte set CcCompoundName = '' where Cas = '65195-55-3' -- Abamectin B1a
 update analyte set CcCompoundName = '' where Cas = '65195-56-4' -- Abamectin B1b
 update analyte set CcCompoundName = '' where Cas = '68359-37-5a' -- Cyfluthrin-1
 update analyte set CcCompoundName = '' where Cas = '68359-37-5b' -- Cyfluthrin-2
 update analyte set CcCompoundName = '' where Cas = '68359-37-5c' -- Cyfluthrin-3
 update analyte set CcCompoundName = '' where Cas = '79-29-8 +107-83-5' -- 2-methypentane + 2,3-dimethylbutane 
 update analyte set CcCompoundName = '' where Cas = '89-81-6' -- Piperitone
 update analyte set CcCompoundName = 'hexahydro_thymol' where Cas = '89-83-8' -- Thymol
 update analyte set CcCompoundName = '' where Cas = 'TOTBUT'  -- Total Butanes
 update analyte set CcCompoundName = '' where Cas = 'TOTCAN'  -- Total Cannabinoids
 update analyte set CcCompoundName = '' where Cas = 'TOTHEX'  -- Total Hexanes
 update analyte set CcCompoundName = '' where Cas = 'TOTPENT' -- Total Pentanes
 update analyte set CcCompoundName = '' where Cas = 'TOTTERP' -- Total Terpenes
 update analyte set CcCompoundName = '' where Cas = 'TOTTHC+' -- Total THC PLUS
 update analyte set CcCompoundName = '' where Cas = 'VISUAL'  --  Visual Inspection
 update analyte set CcCompoundName = 'fenchol' where Cas = '2217-02-9' -- Endo-Fenchyl Alcohol
 update analyte set CcCompoundName = '' where Cas = '99-87-6' -- rho--Cymene <no longer used>

 select p.Slug, p.Name, p.LabId, a.Cas,a.Id, a.Name, a.CcCompoundName, acf.Id, acf.CoaName, acf.Id, acf.LabId
  from Analyte a
  left join PanelAnalyte pa on pa.AnalyteId = a.Id
  left join Panel p on pa.PanelId = p.Id
  left join AnalyteCoAFormat acf on acf.AnalyteId = a.Id and p.LabId = acf.LabId
-- where pa.AnalyteId in (221)
  where a.Cas in (
'10458-14-7',
'106-22-9',
'112-14-1',
'113-48-4a',
'113-48-4b',
'116-26-7',
'80-57-9',
'18309-28-9',
'13877-91-3-cis',
'13877-91-3-cis+13877-91-3-trans',
'13877-91-3-trans',
'14073-97-3',
'14073-97-3+10458-14-7',
'18172-67-3+3387-41-5',
'18794-84-8',
'2244-16-8',
'25402-06-6',
'4221-98-1+469-61-4',
'4466-14-2',
'4674-50-4',
'499-75-2',
'527-84-4',
'535-77-3',
'535-77-3+527-84-4+99-87-6',
'5392-40-5-cis',
'5392-40-5-cis+5392-40-5-trans',
'5392-40-5-trans',
'546-80-5',
'54774-45-7',
'562-74-3',
'638-36-8 ',
'65195-55-3',
'65195-56-4',
'68359-37-5a',
'68359-37-5b',
'68359-37-5c',
'79-29-8 +107-83-5',
'89-81-6',
'89-83-8'
  )


 --rollback
 --commit