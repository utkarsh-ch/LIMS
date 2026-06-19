using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ConstituentExportViews : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                Create View [dbo].[xExportPanelAnalyteConstituents]
                As
                select compp.name, compan.cas as ComputedCas, compan.Name as ComputedName, conan.Cas as ConstituentCas, conan.Name as ConstituentName, pac.Weighting, l.Slug
                from PanelAnalyteConstituent pac
                join PanelAnalyte comppa on pac.ComputedPanelAnalyteId = comppa.id
                join Panel compp on comppa.PanelId = compp.id
                join Lab l on compp.LabId = l.id
                join Analyte compan on comppa.AnalyteId = compan.id
                join PanelAnalyte conpa on pac.ConstituentPanelAnalyteId = conpa.id
                join Analyte conan on conpa.AnalyteId = conan.id
            ");

            migrationBuilder.Sql(@"
                create view dbo.xExportComputedPanelAnalytes
                as
                select p.name as Panel, an.cas as ComputedCas, an.name as ComputedAnalyte, pa.ComputeReplicate, pa.ComputeAggregate, l.slug as Lab
                from PanelAnalyte pa
                join panel p on pa.panelid = p.id
                join analyte an on pa.analyteid = an.id
                join lab l on p.labid = l.id
                where pa.ComputeAggregate = 1 or pa.ComputeReplicate = 1
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
