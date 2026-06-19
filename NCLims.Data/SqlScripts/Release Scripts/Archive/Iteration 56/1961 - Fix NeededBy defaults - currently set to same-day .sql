begin tran

 DECLARE @LabId AS Int=(select Id from Lab where Slug='NCTL')

 insert into NeededBy (LabId,ReceivedDow,NeededByDow,NeededByTime,TestCategoryId,Active,Deleted,ModifiedOn,CreatedOn)
 values
 (@LabId,'Monday','Thursday','12:00',13,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',13,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',13,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',13,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',13,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',15,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',15,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',15,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',15,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',15,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',16,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',16,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',16,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',16,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',16,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',17,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',17,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',17,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',17,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',17,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',18,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',18,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',18,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',18,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',18,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',19,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',19,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',19,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',19,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',19,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',20,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',20,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',20,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',20,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',20,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',21,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',21,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',21,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',21,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',21,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',22,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',22,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',22,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',22,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',22,1,0,GETDATE(),GETDATE()),

 (@LabId,'Monday','Thursday','12:00',23,1,0,GETDATE(),GETDATE()),
 (@LabId,'Tuesday','Friday','12:00',23,1,0,GETDATE(),GETDATE()),
 (@LabId,'Wednesday','Monday','12:00',23,1,0,GETDATE(),GETDATE()),
 (@LabId,'Thursday','Tuesday','12:00',23,1,0,GETDATE(),GETDATE()),
 (@LabId,'Friday','Wednesday','12:00',23,1,0,GETDATE(),GETDATE());


 --rollback
--commit