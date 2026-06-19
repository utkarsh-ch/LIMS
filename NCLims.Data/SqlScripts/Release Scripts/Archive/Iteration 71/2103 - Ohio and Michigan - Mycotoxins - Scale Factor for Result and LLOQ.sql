begin tran

update panel
set ScaleFactor = 1000
where slug = 'MYCO'

-- commit
-- rollback
