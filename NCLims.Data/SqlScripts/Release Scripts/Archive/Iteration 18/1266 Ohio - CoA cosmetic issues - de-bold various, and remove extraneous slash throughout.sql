declare @labid int
set @labid = (select id from Lab where StateId = (select Id from State where Abbreviation = 'OH'))

UPDATE COA
  SET COA.BoldStyle = 0
  FROM AnalyteCoAFormat AS COA
  JOIN Analyte A on A.Id=COA.AnalyteId
  WHERE COA.LabId = @labid
  and BoldStyle=1
  and (A.Cas='TOTAFLA' OR A.Cas='168316-95-8' OR A.Cas='1330-20-7')


UPDATE P
  SET P.NonPlantSop = P.PlantSop
  FROM Panel AS P
  WHERE P.LabId = @labid 