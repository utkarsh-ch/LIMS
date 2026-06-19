using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReferenceStandardConcentrationAdditions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferenceStandardConcentration_Analyte_AnalyteId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferenceStandardConcentration_ReferenceStandardCompound_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.DropIndex(
                name: "IX_ReferenceStandardConcentration_AnalyteId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.DropIndex(
                name: "IX_ReferenceStandardConcentration_PurchasedReagentLabAssetId_AnalyteId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.DropColumn(
                name: "AnalyteId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.AlterColumn<int>(
                name: "ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardConcentration_PurchasedReagentLabAssetId_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration",
                columns: new[] { "PurchasedReagentLabAssetId", "ReferenceStandardCompoundId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReferenceStandardConcentration_ReferenceStandardCompound_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration",
                column: "ReferenceStandardCompoundId",
                principalTable: "ReferenceStandardCompound",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferenceStandardConcentration_ReferenceStandardCompound_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.DropIndex(
                name: "IX_ReferenceStandardConcentration_PurchasedReagentLabAssetId_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration");

            migrationBuilder.AlterColumn<int>(
                name: "ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AnalyteId",
                table: "ReferenceStandardConcentration",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardConcentration_AnalyteId",
                table: "ReferenceStandardConcentration",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardConcentration_PurchasedReagentLabAssetId_AnalyteId",
                table: "ReferenceStandardConcentration",
                columns: new[] { "PurchasedReagentLabAssetId", "AnalyteId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReferenceStandardConcentration_Analyte_AnalyteId",
                table: "ReferenceStandardConcentration",
                column: "AnalyteId",
                principalTable: "Analyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReferenceStandardConcentration_ReferenceStandardCompound_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration",
                column: "ReferenceStandardCompoundId",
                principalTable: "ReferenceStandardCompound",
                principalColumn: "Id");
        }
    }
}
