begin tran
  select Slug, Name, Units, MeasuredUnits
    from Panel
    where LabId = 1003 and Slug = 'HOM'

  update Panel
    set 
        MeasuredUnits = 'mg/L',
        Units = 'mg/L'
    where LabId = 1003 and Slug = 'HOM'

  select Slug, Name, Units, MeasuredUnits
    from Panel
    where LabId = 1003 and Slug = 'HOM'

--rollback
--commit
