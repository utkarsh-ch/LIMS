using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedDateFilterInZohoViews : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE or ALTER view [dbo].[Zoho_MicrobialsTableMichiganView]
            AS
            SELECT LabSampleNr, CCOrder, CCId, ItemBrand, SourceHarvestInfo, Strain, CAST(CompletedDate AS DATE) CompletedDate, [Total Yeast & Mold],
            [Total Coliforms],[Aspergillus],[E. Coli],[Salmonella]
            from 
             (
                select s.LabSampleNr, s.ItemBrand, s.SourceHarvestInfo,
				s.Strain, ic.Name as ItemCategoryName, 
				s.Id, sp.AcquiredOn as CompletedDate,
				Substring(s.ConfidentCannabisId, 1,Charindex('.', s.ConfidentCannabisId)-1) as CCOrder,
                Substring(s.ConfidentCannabisId, Charindex('.', s.ConfidentCannabisId)+1, LEN(s.ConfidentCannabisId)) as  CCId, spa.AverageResult, a.Name
                from Sample s join SamplePanel sp on s.Id = sp.SampleId
            join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id
            join PanelAnalyte pa on pa.AnalyteId = spa.AnalyteId and pa.PanelId = sp.PanelId
            join Analyte a on a.Id = pa.AnalyteId
            join Panel p on p.Id = pa.PanelId
            join ItemCategory ic on ic.Id = s.ItemCategoryId
            where p.Slug ='MICRO' and s.LabId=1003 and sp.AcquiredOn >= DATEADD(day,-548, GETDATE())
            ) x
            pivot 
            (
                max(AverageResult)
                for Name in ([Total Yeast & Mold],[Total Coliforms],[Aspergillus],[E. Coli],[Salmonella])
            ) p ");

            migrationBuilder.Sql(@"
            CREATE or ALTER view [dbo].[Zoho_MicrobialsTableOhioView]
            AS
            SELECT LabSampleNr, CCOrder, CCId, ItemBrand, SourceHarvestInfo, Strain, CAST(CompletedDate AS DATE) CompletedDate, [Total Yeast & Mold],
            [Total Aerobic Bacteria],[Total Coliforms],[Bile-Tolerant Gram-Negative Bacteria],[E. Coli],[Salmonella]
            from 
             (
                select s.LabSampleNr, s.ItemBrand, s.SourceHarvestInfo,
				s.Strain, ic.Name as ItemCategoryName, 
				s.Id,sp.AcquiredOn as CompletedDate,
				Substring(s.ConfidentCannabisId, 1,Charindex('.', s.ConfidentCannabisId)-1) as CCOrder,
            Substring(s.ConfidentCannabisId, Charindex('.', s.ConfidentCannabisId)+1, LEN(s.ConfidentCannabisId)) as  CCId, spa.AverageResult, a.Name
                from Sample s join SamplePanel sp on s.Id = sp.SampleId
            join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id
            join PanelAnalyte pa on pa.AnalyteId = spa.AnalyteId and pa.PanelId = sp.PanelId
            join Analyte a on a.Id = pa.AnalyteId
            join Panel p on p.Id = pa.PanelId
            join ItemCategory ic on ic.Id = s.ItemCategoryId
            where p.Slug ='MICRO' and s.LabId=1001 and sp.AcquiredOn >= DATEADD(day,-548, GETDATE())
            ) x
            pivot 
            (
                max(AverageResult)
                for Name in ([Total Yeast & Mold],[Total Aerobic Bacteria],[Total Coliforms],[Bile-Tolerant Gram-Negative Bacteria],[E. Coli],[Salmonella])
            ) p ");

            migrationBuilder.Sql(@"
            CREATE or ALTER view [dbo].[Zoho_PotencyTableMichiganView]
            AS
            SELECT LabSampleNr, CCOrder, CCId, ItemBrand, SourceHarvestInfo, Strain, NeededBy, ItemCategoryName, CAST(CompletedDate AS DATE) CompletedDate,
             ClientName, CientLicenseNumber,
            [CBC],[CBD],[CBDa],[CBDV],[CBG],[CBGa],[CBN],[delta8-THC],[delta9-THC],[THCa],[THCV],[THCVa],[Total Cannabinoids],[Total CBD],[Total THC]
            from 
             (
                select s.LabSampleNr, s.ItemBrand, s.SourceHarvestInfo,
				s.Strain, s.NeededBy, ic.Name as ItemCategoryName, 
				s.Id,c.Name as ClientName, c.License as CientLicenseNumber, sp.AcquiredOn as CompletedDate,
				Substring(s.ConfidentCannabisId, 1,Charindex('.', s.ConfidentCannabisId)-1) as CCOrder,
                Substring(s.ConfidentCannabisId, Charindex('.', s.ConfidentCannabisId)+1, LEN(s.ConfidentCannabisId)) as  CCId, spa.AverageResult, a.Name
                from Sample s join SamplePanel sp on s.Id = sp.SampleId
                join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id
                join PanelAnalyte pa on pa.AnalyteId = spa.AnalyteId and pa.PanelId = sp.PanelId
                join Analyte a on a.Id = pa.AnalyteId
                join Panel p on p.Id = pa.PanelId
                join ItemCategory ic on ic.Id = s.ItemCategoryId
                Join Manifest m on m.Id = s.ManifestId
                Join ClientStateLicense csl on csl.Id= m.ClientStateLicenseId
                join Client c on c.Id = csl.ClientId
                where p.Slug ='POT' and s.LabId=1003 and sp.AcquiredOn >= DATEADD(day,-548, GETDATE())
            ) x
            pivot 
            (
                max(AverageResult)
                for Name in ([CBC],[CBD],[CBDa],[CBDV],[CBG],[CBGa],[CBN],[delta8-THC],[delta9-THC],[THCa],[THCV],[THCVa],[Total Cannabinoids],[Total CBD],[Total THC])
            ) p ");

            migrationBuilder.Sql(@"
            CREATE or ALTER view [dbo].[Zoho_PotencyTableOhioView]
            AS
            SELECT LabSampleNr, CCOrder, CCId, ItemBrand, SourceHarvestInfo, Strain, NeededBy, ItemCategoryName, CAST(CompletedDate AS DATE) CompletedDate,
            ClientName, CientLicenseNumber,
            [CBC],[CBD],[CBDa],[CBDV],[CBG],[CBGa],[CBN],[delta8-THC],[delta9-THC],[THCa],[THCV],[THCVa],[Total Cannabinoids],[Total CBD],[Total THC]
            from 
             (
                select s.LabSampleNr, s.ItemBrand, s.SourceHarvestInfo,
				s.Strain, s.NeededBy, ic.Name as ItemCategoryName, 
				s.Id,c.Name as ClientName, c.License as CientLicenseNumber,sp.AcquiredOn as CompletedDate,
				Substring(s.ConfidentCannabisId, 1,Charindex('.', s.ConfidentCannabisId)-1) as CCOrder,
            Substring(s.ConfidentCannabisId, Charindex('.', s.ConfidentCannabisId)+1, LEN(s.ConfidentCannabisId)) as  CCId, spa.AverageResult, a.Name
                from Sample s join SamplePanel sp on s.Id = sp.SampleId
            join SamplePanelAnalyte spa on spa.SamplePanelId = sp.Id
            join PanelAnalyte pa on pa.AnalyteId = spa.AnalyteId and pa.PanelId = sp.PanelId
            join Analyte a on a.Id = pa.AnalyteId
            join Panel p on p.Id = pa.PanelId
            join ItemCategory ic on ic.Id = s.ItemCategoryId
            Join Manifest m on m.Id = s.ManifestId
            Join ClientStateLicense csl on csl.Id= m.ClientStateLicenseId
            join Client c on c.Id = csl.ClientId
            where p.Slug ='POT' and s.LabId=1001 and sp.AcquiredOn >= DATEADD(day,-548, GETDATE())
            ) x
            pivot 
            (
                max(AverageResult)
                for Name in ([CBC],[CBD],[CBDa],[CBDV],[CBG],[CBGa],[CBN],[delta8-THC],[delta9-THC],[THCa],[THCV],[THCVa],[Total Cannabinoids],[Total CBD],[Total THC])
            ) p ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
