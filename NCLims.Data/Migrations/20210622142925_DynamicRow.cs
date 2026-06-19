using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class DynamicRow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_StateId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId_ClientLicenseTypeId_OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId",
                table: "AnalyteCoAFormat");

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseTypeId",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseTypeId",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseTypeId",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId",
                table: "InstrumentTypeAnalyteLoq",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_ClientLicenseTypeId",
                table: "InstrumentTypeAnalyteLoq",
                column: "ClientLicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId",
                table: "AnalyteStateFileFormat",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_ClientLicenseTypeId",
                table: "AnalyteStateFileFormat",
                column: "ClientLicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_OtherCategoryId",
                table: "AnalyteStateFileFormat",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId",
                table: "AnalyteLimit",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_ClientLicenseTypeId",
                table: "AnalyteCoAFormat",
                column: "ClientLicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_OtherCategoryId",
                table: "AnalyteCoAFormat",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteCoAFormat",
                columns: new[] { "LabId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_ClientLicenseType_ClientLicenseTypeId",
                table: "AnalyteCoAFormat",
                column: "ClientLicenseTypeId",
                principalTable: "ClientLicenseType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteCoAFormat",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_ClientLicenseType_ClientLicenseTypeId",
                table: "AnalyteStateFileFormat",
                column: "ClientLicenseTypeId",
                principalTable: "ClientLicenseType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteStateFileFormat",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_ClientLicenseType_ClientLicenseTypeId",
                table: "InstrumentTypeAnalyteLoq",
                column: "ClientLicenseTypeId",
                principalTable: "ClientLicenseType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_OtherCategory_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_ClientLicenseType_ClientLicenseTypeId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_ClientLicenseType_ClientLicenseTypeId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_ClientLicenseType_ClientLicenseTypeId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_OtherCategory_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_ClientLicenseTypeId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_ClientLicenseTypeId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_ClientLicenseTypeId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "ClientLicenseTypeId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "ClientLicenseTypeId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "ClientLicenseTypeId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId",
                table: "InstrumentTypeAnalyteLoq",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "StateId", "ItemCategoryId", "ItemTypeId", "TestCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId",
                table: "AnalyteStateFileFormat",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteStateFileFormat",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId",
                table: "AnalyteLimit",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId_ClientLicenseTypeId_OtherCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId", "ClientLicenseTypeId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId",
                table: "AnalyteCoAFormat",
                column: "LabId");
        }
    }
}
