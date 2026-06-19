using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class FileStorage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FileStorage",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    FileName = table.Column<string>(maxLength: 150, nullable: false),
                    NewFileName = table.Column<string>(maxLength: 50, nullable: false),
                    FolderPath = table.Column<string>(maxLength: 50, nullable: false),
                    ClientId = table.Column<int>(nullable: true),
                    SampleId = table.Column<int>(nullable: true),
                    ReportFileId = table.Column<int>(nullable: true),
                    RawDataFileId = table.Column<int>(nullable: true),
                    FileCreatedOn = table.Column<DateTime>(nullable: false),
                    FileModifiedOn = table.Column<DateTime>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileStorage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileStorage_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FileStorage_RawDataFile_RawDataFileId",
                        column: x => x.RawDataFileId,
                        principalTable: "RawDataFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FileStorage_ReportFile_ReportFileId",
                        column: x => x.ReportFileId,
                        principalTable: "ReportFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FileStorage_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_ClientId",
                table: "FileStorage",
                column: "ClientId",
                unique: true,
                filter: "[ClientId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_NewFileName",
                table: "FileStorage",
                column: "NewFileName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_RawDataFileId",
                table: "FileStorage",
                column: "RawDataFileId",
                unique: true,
                filter: "[RawDataFileId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_ReportFileId",
                table: "FileStorage",
                column: "ReportFileId",
                unique: true,
                filter: "[ReportFileId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_SampleId",
                table: "FileStorage",
                column: "SampleId",
                unique: true,
                filter: "[SampleId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FileStorage");
        }
    }
}
