using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class SomeConstraintsCleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropIndex(
            //    name: "IX_Analyte_Name_StateId_LabId",
            //    table: "Analyte");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Analyte_Cas",
        //        table: "Analyte",
        //        column: "Cas",
        //        unique: true,
        //        filter: "[Cas] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Analyte_Cas",
                table: "Analyte");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Analyte_Name_StateId_LabId",
            //    table: "Analyte",
            //    columns: new[] { "Name", "StateId", "LabId" },
            //    unique: true,
            //    filter: "[StateId] IS NOT NULL AND [LabId] IS NOT NULL");
        }
    }
}
