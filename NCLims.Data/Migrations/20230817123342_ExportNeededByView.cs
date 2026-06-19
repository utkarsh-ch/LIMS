using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ExportNeededByView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                create or alter view xExportNeededBy
                  as
                    select tc.Name as TestCategory, nb.MicroSelected, nb.ReceivedDow, nb.NeededByDow, nb.NeededByTime, l.slug
                      from NeededBy nb
                      join TestCategory tc on nb.TestCategoryId = tc.id
                      join lab l on nb.LabId = l.id
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("drop view xExportNeededBy");
        }
    }
}
