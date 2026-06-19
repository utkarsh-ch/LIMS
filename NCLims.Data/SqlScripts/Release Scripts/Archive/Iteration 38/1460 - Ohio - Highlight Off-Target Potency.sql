begin tran

DECLARE @StateId AS Int=(select StateId from Lab where Slug='NCTL' )
DECLARE @ShakeTrim AS Int=(select Id from ItemCategory where Name='Shake/Trim' and StateId=@StateId)
DECLARE @ShakeTrimStrain AS Int=(select Id from ItemCategory where Name='Shake/Trim (By Strain)' and StateId=@StateId)
DECLARE @BulkFlowerBuds AS Int=(select Id from ItemCategory where Name='Bulk Flower/Buds' and StateId=@StateId)
DECLARE @PlantMaterial AS Int=(select Id from ItemCategory where Name='Plant Material for Vaporization' and StateId=@StateId)
DECLARE @OilforOralAdministration AS Int=(select Id from ItemCategory where Name='Oil for Oral Administration' and StateId=@StateId)
DECLARE @CapsuleforOralAdministration AS Int=(select Id from ItemCategory where Name='Capsule for Oral Administration' and StateId=@StateId)
DECLARE @BulkEdible AS Int=(select Id from ItemCategory where Name='Bulk Edible' and StateId=@StateId)
DECLARE @LotionCream AS Int=(select Id from ItemCategory where Name='Lotion/Cream' and StateId=@StateId)
DECLARE @LotionCreamforTopicalAdministration AS Int=(select Id from ItemCategory where Name='Lotion/Cream for Topical Administration' and StateId=@StateId)
DECLARE @TransdermalPatches AS Int=(select Id from ItemCategory where Name='Transdermal Patches' and StateId=@StateId)
DECLARE @EdibleforOralAdministration AS Int=(select Id from ItemCategory where Name='Edible for Oral Administration' and StateId=@StateId)
DECLARE @OintmentforTopicalAdministration AS Int=(select Id from ItemCategory where Name='Ointment for Topical Administration' and StateId=@StateId)
DECLARE @TincturesforOralAdministration AS Int=(select Id from ItemCategory where Name='Tinctures for Oral Administration' and StateId=@StateId)
DECLARE @SublingualforOralAdministration AS Int=(select Id from ItemCategory where Name='Sublingual for Oral Administration' and StateId=@StateId)
DECLARE @MeteredOilorSolidforVaporization AS Int=(select Id from ItemCategory where Name='Metered Oil or Solid for Vaporization' and StateId=@StateId)
DECLARE @BulkConcentrate AS Int=(select Id from ItemCategory where Name='Bulk Concentrate' and StateId=@StateId)
DECLARE @BulkKief AS Int=(select Id from ItemCategory where Name='Bulk Kief' and StateId=@StateId)

 insert into PotencyTargetGroup(ItemCategoryId,TargetGroup,PotencyRule,UnitsOfMeasure,Active,Deleted)
 values
 (@ShakeTrim,1,1,2,1,0),
 (@ShakeTrimStrain,1,1,2,1,0),
 (@BulkFlowerBuds,2,1,2,1,0),
 (@PlantMaterial,2,1,2,1,0),
 (@OilforOralAdministration,3,2,1,1,0),
 (@CapsuleforOralAdministration,3,2,1,1,0),
 (@BulkEdible,4,2,1,1,0),
 (@LotionCream,5,2,1,1,0),
 (@LotionCreamforTopicalAdministration,5,2,1,1,0),
 (@TransdermalPatches,6,2,1,1,0),
 (@EdibleforOralAdministration,4,2,1,1,0),
 (@OintmentforTopicalAdministration,5,2,1,1,0),
 (@TincturesforOralAdministration,7,2,1,1,0),
 (@SublingualforOralAdministration,7,2,1,1,0),
 (@MeteredOilorSolidforVaporization,8,1,2,1,0),
 (@BulkConcentrate,8,1,2,1,0),
 (@BulkKief,9,1,2,1,0)

 select * from PotencyTargetGroup  -- Should get 17 rows

 --rollback
 --commit

