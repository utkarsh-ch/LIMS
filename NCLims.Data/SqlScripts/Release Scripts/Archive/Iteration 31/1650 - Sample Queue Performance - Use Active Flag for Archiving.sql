update sample
set Active = 0
where ModifiedOn < DateAdd(Day, -30, getutcdate())




