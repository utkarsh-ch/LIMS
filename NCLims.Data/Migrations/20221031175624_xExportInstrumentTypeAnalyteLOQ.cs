using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class xExportInstrumentTypeAnalyteLOQ : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    ALTER view [dbo].[xExportInstrumentTypeAnalyteLOQ]
                    as

                    select an.Cas, 
                    an.Name as Analyte, 
                    int.Name as InstrumentType, 
                    ital.InstrumentLLoq,
                    ital.InstrumentULoq,
                    it.Name as ItemType,
                    ital.EffectiveOn,
                    ital.Retest,
                    s.Abbreviation as State
                    from InstrumentTypeAnalyteLoq ital
                    join InstrumentType int on int.Id=ital.InstrumentTypeId
                    join analyte an on ital.AnalyteId = an.Id
                    join state s on ital.stateid = s.id
                    left join ItemType it on ital.ItemTypeId = it.id
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
