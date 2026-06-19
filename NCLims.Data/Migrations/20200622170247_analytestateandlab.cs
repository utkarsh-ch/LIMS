using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class analytestateandlab : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Analyte_Name",
                schema: "ncl",
                table: "Analyte");

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                schema: "ncl",
                table: "Analyte",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                schema: "ncl",
                table: "Analyte",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_LabId",
                schema: "ncl",
                table: "Analyte",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_StateId",
                schema: "ncl",
                table: "Analyte",
                column: "StateId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Analyte_Name_StateId_LabId",
            //    schema: "ncl",
            //    table: "Analyte",
            //    columns: new[] { "Name", "StateId", "LabId" },
            //    unique: true,
            //    filter: "[StateId] IS NOT NULL AND [LabId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_Lab_LabId",
                schema: "ncl",
                table: "Analyte",
                column: "LabId",
                principalSchema: "ncl",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_State_StateId",
                schema: "ncl",
                table: "Analyte",
                column: "StateId",
                principalSchema: "ncl",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_Lab_LabId",
                schema: "ncl",
                table: "Analyte");

            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_State_StateId",
                schema: "ncl",
                table: "Analyte");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_LabId",
                schema: "ncl",
                table: "Analyte");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_StateId",
                schema: "ncl",
                table: "Analyte");

            //migrationBuilder.DropIndex(
            //    name: "IX_Analyte_Name_StateId_LabId",
            //    schema: "ncl",
            //    table: "Analyte");

            migrationBuilder.DropColumn(
                name: "LabId",
                schema: "ncl",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "StateId",
                schema: "ncl",
                table: "Analyte");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Name",
                schema: "ncl",
                table: "Analyte",
                column: "Name",
                unique: true);
        }
    }
}
