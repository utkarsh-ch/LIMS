begin tran

--commit
--rollback

DECLARE @labid INT = (SELECT id FROM Lab WITH (NOLOCK) WHERE slug = 'NCTL');

delete from PanelAnalyte where PanelId = (select Id from Panel where slug = 'EA' and LabId = @labid) 
 and AnalyteId = (Select id from Analyte where  cas='7704-34-9')

update AnalyteCoAFormat set CoaName = 'Nickel60' 
where AnalyteId = (
    SELECT Id FROM Analyte WHERE  Cas = '13981-80-1'
);

update AnalyteCoAFormat set CoaName = 'Potassium' 
where AnalyteId = (
    SELECT Id FROM Analyte WHERE  Cas = '7440-09-07'
);

-- For Production if Potassium is not there
--INSERT INTO AnalyteCoAFormat (
--    Active, Deleted, AnalyteId, CoaName, CoaOrder, BoldStyle,
--    LabId, ItemCategoryId, ItemTypeId, CreatedOn, ModifiedBy, ModifiedOn
--)
--VALUES (
--    1, 0, (SELECT Id FROM Analyte WHERE Cas = '7440-09-07'), 'Potassium', 0, 0,
--    1001, NULL, NULL, GETDATE(), NULL, GETDATE()
--);

