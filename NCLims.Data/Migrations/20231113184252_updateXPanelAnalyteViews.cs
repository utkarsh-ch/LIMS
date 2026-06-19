using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class updateXPanelAnalyteViews : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View xExportComputedPanelAnalytes");

            migrationBuilder.Sql(@"
                Create view [dbo].[xExportPanelAnalytes]
                as
                select p.name as Panel, an.cas as Cas, an.name as Analyte, pa.ComputeReplicate, 
				pa.ComputeAggregate, pa.EffectiveStartDate, pa.EffectiveEndDate, l.slug as Lab
                from PanelAnalyte pa
                join panel p on pa.panelid = p.id
                join analyte an on pa.analyteid = an.id
                join lab l on p.labid = l.id
            ");

            migrationBuilder.Sql(@"
                Create Or Alter View [dbo].[xExportPanelAnalyteConstituents]
                As
                select compp.name as Panel, compan.cas as ComputedCas, compan.Name as ComputedName, conan.Cas as ConstituentCas, 
				conan.Name as ConstituentName, pac.Weighting, pac.EffectiveStartDate, pac.EffectiveEndDate,  l.Slug as Lab
                from PanelAnalyteConstituent pac
                join PanelAnalyte comppa on pac.ComputedPanelAnalyteId = comppa.id
                join Panel compp on comppa.PanelId = compp.id
                join Lab l on compp.LabId = l.id
                join Analyte compan on comppa.AnalyteId = compan.id
                join PanelAnalyte conpa on pac.ConstituentPanelAnalyteId = conpa.id
                join Analyte conan on conpa.AnalyteId = conan.id
            ");


        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
