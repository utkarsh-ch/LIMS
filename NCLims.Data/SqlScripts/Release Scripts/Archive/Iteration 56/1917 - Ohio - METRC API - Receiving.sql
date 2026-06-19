  
  DECLARE @StateId AS Int=(select StateId from Lab where Slug='NCTL' )

  update Lab
  set MetrcVendorKey='QSzakSocn9W3JSaWUZ8SLTvMU9L0wtWa0skH9kcBXQxasWc8'
  where StateId=@StateId

  update LabLicense
  set Name='MMCPL00010',LicenseNumber='MMCPL00010'
  where StateId=@StateId