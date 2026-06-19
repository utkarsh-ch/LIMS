begin tran

  insert into PotencyTargetGroup(ItemCategoryId,TargetGroup,PotencyRule,UnitsOfMeasure,CreatedOn,
  ModifiedOn,Active,Deleted)
  values
  (30,2,1,2,GETDATE(),GETDATE(),1,0),
  (31,2,1,2,GETDATE(),GETDATE(),1,0),
  (20,8,1,2,GETDATE(),GETDATE(),1,0),
  (21,8,1,2,GETDATE(),GETDATE(),1,0),
  (24,7,2,1,GETDATE(),GETDATE(),1,0),
  (25,7,2,1,GETDATE(),GETDATE(),1,0),
  (23,5,2,1,GETDATE(),GETDATE(),1,0),
  (29,5,2,1,GETDATE(),GETDATE(),1,0),
  (22,4,2,1,GETDATE(),GETDATE(),1,0),
  (61,2,1,2,GETDATE(),GETDATE(),1,0),
  (62,2,1,2,GETDATE(),GETDATE(),1,0),
  (19,9,1,2,GETDATE(),GETDATE(),1,0),
  (32,1,1,2,GETDATE(),GETDATE(),1,0),
  (34,1,1,2,GETDATE(),GETDATE(),1,0),
  (33,1,1,2,GETDATE(),GETDATE(),1,0),
  (26,8,2,2,GETDATE(),GETDATE(),1,0),
  (35,2,1,2,GETDATE(),GETDATE(),1,0)

--commit
--rollback


