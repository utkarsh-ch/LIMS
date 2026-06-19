using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class UpdateXImportView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder
                .Sql(@"
                    ALTER view [dbo].[xExportInstrumentTypeAnalyteLOQ]
                    as

                    select an.Cas, 
                    an.Name as Analyte, 
                    inst.Name as InstrumentType, 
                    ital.InstrumentLLoq,
                    ital.InstrumentULoq,
                    it.Name as ItemType,
                    ital.EffectiveOn,
                    ital.Retest,
                    l.slug as lab
                    from InstrumentTypeAnalyteLoq ital
                    join InstrumentType inst on inst.Id=ital.InstrumentTypeId
                    join analyte an on ital.AnalyteId = an.Id
					join lab l on inst.labid = l.id
                    left join ItemType it on ital.ItemTypeId = it.id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
