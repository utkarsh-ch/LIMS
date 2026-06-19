using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class RefStandardCompoundAdditions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReferenceStandardCompound_LabAssetTypeId_AnalyteId",
                table: "ReferenceStandardCompound");

            migrationBuilder.AddColumn<int>(
                name: "MixturePercent",
                table: "ReferenceStandardCompound",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StandardCas",
                table: "ReferenceStandardCompound",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StandardName",
                table: "ReferenceStandardCompound",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardCompound_LabAssetTypeId",
                table: "ReferenceStandardCompound",
                column: "LabAssetTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReferenceStandardCompound_LabAssetTypeId",
                table: "ReferenceStandardCompound");

            migrationBuilder.DropColumn(
                name: "MixturePercent",
                table: "ReferenceStandardCompound");

            migrationBuilder.DropColumn(
                name: "StandardCas",
                table: "ReferenceStandardCompound");

            migrationBuilder.DropColumn(
                name: "StandardName",
                table: "ReferenceStandardCompound");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardCompound_LabAssetTypeId_AnalyteId",
                table: "ReferenceStandardCompound",
                columns: new[] { "LabAssetTypeId", "AnalyteId" },
                unique: true);
        }
    }
}
