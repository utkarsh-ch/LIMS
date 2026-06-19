DECLARE @LabId_NCTL INT = (SELECT Id FROM Lab WHERE Slug = 'NCTL');
DECLARE @LabId_NCTLM INT = (SELECT Id FROM Lab WHERE Slug = 'NCTLM');

update panel set CcTestPackageId = 42265, CcCategoryName = 'Microbial' where Slug ='PLANTPATH' and LabId = @LabId_NCTL
update panel set CcTestPackageId = 79688, CcCategoryName = 'Microbial' where Slug ='PLANTPATH' and LabId = @LabId_NCTLM