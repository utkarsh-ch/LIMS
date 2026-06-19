begin tran

update Panel
set Units = TRIM(Units)

--Rollback
--Commit

