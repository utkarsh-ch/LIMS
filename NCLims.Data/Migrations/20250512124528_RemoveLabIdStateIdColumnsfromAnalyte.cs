using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class RemoveLabIdStateIdColumnsfromAnalyte : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.Sql(@"
            //    IF EXISTS (
            //        SELECT name 
            //        FROM sys.indexes 
            //        WHERE name = 'IX_Analyte_Cas_StateId_LabId' 
            //          AND object_id = OBJECT_ID('Analyte')
            //    )
            //    DROP INDEX IX_Analyte_Cas_StateId_LabId ON Analyte;
            //    ");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_Analyte_Lab_LabId",
            //    table: "Analyte");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_Analyte_State_StateId",
            //    table: "Analyte");

            //migrationBuilder.DropIndex(
            //    name: "IX_Analyte_LabId",
            //    table: "Analyte");

            //migrationBuilder.DropIndex(
            //    name: "IX_Analyte_StateId",
            //    table: "Analyte");

            //migrationBuilder.DropColumn(
            //    name: "LabId",
            //    table: "Analyte");

            //migrationBuilder.DropColumn(
            //    name: "StateId",
            //    table: "Analyte");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Analyte",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Analyte",
                type: "int",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_LabId",
                table: "Analyte",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_StateId",
                table: "Analyte",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_Lab_LabId",
                table: "Analyte",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_State_StateId",
                table: "Analyte",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id");

            migrationBuilder.CreateIndex(
                 name: "IX_Analyte_Cas_StateId_LabId",
                 table: "Analyte",
                 columns: new[] { "Cas", "StateId", "LabId" },
                 unique: true,
                 filter: "[StateId] IS NOT NULL AND [LabId] IS NOT NULL");
        }
    }
}
