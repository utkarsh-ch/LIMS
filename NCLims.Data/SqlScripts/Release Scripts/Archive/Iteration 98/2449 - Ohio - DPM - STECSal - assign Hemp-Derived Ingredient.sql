-- Deployed to Production and QA on 2025-05-20

Begin Tran

-- Commit

--Declare @ItemCategoryId int = (Select Id from ItemCategory where Name='Hemp-Derived Ingredient- External Source')

--Insert Into potencytargetgroup(ItemCategoryId, TargetGroup, PotencyRule, UnitsOfMeasure, Active, Deleted)
--Select @ItemCategoryId, 8, 1, 2, 1, 0