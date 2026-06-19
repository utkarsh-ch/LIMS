--begin tran
declare @stateid int
set @stateid = (select id from State where abbreviation = 'MI')

declare @labid int
set @labid = (select id from lab where slug = 'NCTLM')

declare @itemtypeid int
set @itemtypeid = (select id from ItemType where StateId = @stateid and Name = 'Non-Plant')

Insert into ItemCategory(Name, StateId, ItemTypeId, Active, Deleted) Values('Inhalable Compound Concentrate', @stateid, @itemtypeid, 1, 0)

Insert into ItemCategory(Name, StateId, ItemTypeId, Active, Deleted) Values('Inhalable Compound Concentrate (each)', @stateid, @itemtypeid, 1, 0)
--commit


-- No Sodoku updates are needed for this.   The verdict from Adam is that these new Item Categories are covered by the existing rows.

