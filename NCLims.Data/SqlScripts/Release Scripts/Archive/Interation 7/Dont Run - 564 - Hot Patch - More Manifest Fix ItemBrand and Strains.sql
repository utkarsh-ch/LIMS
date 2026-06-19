update s
set ItemBrand = xif.ItemBrand,
Strain = xif.Strain
--select xif.Package, xif.ItemBrand, xif.Strain,s.*
from xfixmanifest xif
join [AZLIMSPROD].NCLims.dbo.Sample s on xif.Package = s.MetrcPackageNr
