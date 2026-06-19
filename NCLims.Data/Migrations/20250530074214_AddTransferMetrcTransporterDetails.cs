using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddTransferMetrcTransporterDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransferMetrcTransporterDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferMetrcId = table.Column<int>(type: "int", nullable: false),
                    ActualDriverStartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DriverLayoverLeg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverOccupationalLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverVehicleLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleLicensePlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleMake = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferMetrcTransporterDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferMetrcTransporterDetails_TransferMetrc_TransferMetrcId",
                        column: x => x.TransferMetrcId,
                        principalTable: "TransferMetrc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransferMetrcTransporterDetails_TransferMetrcId",
                table: "TransferMetrcTransporterDetails",
                column: "TransferMetrcId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransferMetrcTransporterDetails");
        }
    }
}
