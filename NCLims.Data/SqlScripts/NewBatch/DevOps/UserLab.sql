-- Only execute one time
Begin Tran

Declare @michLabId int = (select Id from lab where slug = 'NCTLM')
Declare @ohioLabId int = (select Id from lab where slug = 'NCTL')

-- Updating Mich AnalystId to Ohio user's id
update lb
set lb.AnalystId = usr.OhioUserId
from dbo.LabBatch lb join (SELECT 
    ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on lb.AnalystId = usr.MichUserId

-- Updating StatusModifiedBy to Ohio user's id
update lb
set lb.StatusModifiedBy = usr.OhioUserId
from dbo.LabBatchSamplePanel lb join (SELECT 
    ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on lb.StatusModifiedBy = usr.MichUserId

-- Updating ApplicationUserId to Ohio user's id
update rp
set rp.ApplicationUserId = usr.OhioUserId
from dbo.ReportHistory rp join (SELECT 
    ohio.Id as OhioUserId,ohio.UserName, mich.Id as MichUserId
FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%') usr on rp.ApplicationUserId = usr.MichUserId


Delete from UserLab
Truncate table UserLab

-- for mich users have both mich and ohio account
Insert into UserLab
Select ohio.Id,@michLabId,1,1,0 FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'

-- for ohio users have both mich and ohio account
Insert into UserLab
Select ohio.Id,@ohioLabId,0,1,0 FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'

-- for users have only mich account
Insert into UserLab
Select mich.Id,@michLabId,1,1,0 FROM AspNetUsers mich 
where mich.UserName like '%m@%' and mich.id not in (Select mich.Id
FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%')

-- for users have ohio account only
Insert into UserLab
Select Id,@ohioLabId,1,1,0 FROM AspNetUsers
where UserName not like '%m@%' and Id not in (
Select ohio.Id FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName= STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%')

-- Deleting mich users who has ohio account as well
Delete mich
FROM AspNetUsers mich join AspNetUsers ohio 
on ohio.UserName = STUFF(mich.UserName, CHARINDEX('m@', mich.UserName), 1, '')
where mich.UserName like '%m@%'

--commit
--rollback