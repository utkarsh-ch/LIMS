using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AssayRequestNeededBySchemaChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssayRequest_Reason_ReasonId",
                table: "AssayRequest");

            migrationBuilder.DropTable(
                name: "Reason");

            migrationBuilder.DropIndex(
                name: "IX_AssayRequest_ReasonId",
                table: "AssayRequest");

            migrationBuilder.DropColumn(
                name: "ReasonId",
                table: "AssayRequest");

            migrationBuilder.AddColumn<bool>(
                name: "FromManifest",
                table: "AssayRequest",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "AssayRequest",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromManifest",
                table: "AssayRequest");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "AssayRequest");

            migrationBuilder.AddColumn<int>(
                name: "ReasonId",
                table: "AssayRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Reason",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2020, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reason", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reason_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssayRequest_ReasonId",
                table: "AssayRequest",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Reason_LabId_Name",
                table: "Reason",
                columns: new[] { "LabId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AssayRequest_Reason_ReasonId",
                table: "AssayRequest",
                column: "ReasonId",
                principalTable: "Reason",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
