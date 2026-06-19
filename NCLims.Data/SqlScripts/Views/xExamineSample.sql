USE [NCLimsQALocal]
GO

/****** Object:  View [dbo].[xExamineSample]    Script Date: 11/1/2022 2:35:27 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE view [dbo].[xExamineSample]
as
select s.id as s_id, sp.id as sp_id, s.LabSampleNr, p.name as Panel, ic.Name as ItemCategory, ic.Id as ic_id, it.Name as ItemType, it.id as it_id, 
tc.name as TestCategory, tc.id as tc_id, pc.Name as PotencyCategory, pc.id as pc_id, s.Retest, s.Inhaled, s.Solvent, 
clc.Name as ClientLicenseCategory, clc.id as clc_id, clt.Name as ClientLicenseType, clt.id as clt_id
from samplePanel sp
left join panel p on sp.panelid = p.id
left join sample s on sp.sampleid = s.id
left join itemcategory ic on s.ItemCategoryId = ic.id
left join itemType it on ic.itemtypeid = it.id
left join testcategory tc on sp.TestCategoryId = tc.id
left join potencyCategory pc on s.PotencyCategoryId = p.id
left join manifest m on s.ManifestId = m.id
left join ClientStateLicense cl on m.ClientStateLicenseId = cl.id
left join ClientLicenseType clt on cl.ClientLicenseTypeId = clt.id
left join ClientLicenseCategory clc on clt.ClientLicenseCategoryId = clc.id




GO


