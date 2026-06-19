  declare @ohioStateId int
  set @ohiostateid = (select id from state where Abbreviation = 'OH')

  declare @michStateId int
  set @michStateId = (select id from state where Abbreviation = 'MI')
  
  delete al
  --select an.cas, an.name, it.stateid as itemtypestateid, al.*
  from analytelimit al
  join analyte an on al.analyteid = an.id
  join itemcategory ic on al.ItemCategoryId = ic.id
  join itemType it on ic.ItemTypeId = it.id
  where an.cas = 'TYAM'
  and al.stateid = @michStateId
  and it.stateid = @ohioStateId


 