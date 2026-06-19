begin tran
  
declare @labId int = (select id from lab where slug = 'NCTL')
declare @analyteIdForCannabinoids int = (select id from Analyte where Cas ='TOTCAN')
declare @analyteIdForTerpenes int = (select id from Analyte where Cas ='TOTTERP')
declare @panelIdForFlower int = (select id from Panel where Name = 
'Cannabinoids Flower' and LabId = @labId)
declare @panelIdForPP int = (select id from Panel where Name = 
'Cannabinoids PP' and LabId = @labId)
declare @panelIdForTerpenes int = (select id from Panel where Slug = 
'TERPS' and LabId = @labId)

 


  insert into PanelAnalyte (PanelId,AnalyteId,CreatedOn,Computed)
  values 
  (@panelIdForFlower,@analyteIdForCannabinoids,GETDATE(),1),
  (@panelIdForPP,@analyteIdForCannabinoids,GETDATE(),1),
  (@panelIdForTerpenes,@analyteIdForTerpenes,GETDATE(),1)

-- rollback
--commit