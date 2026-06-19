using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PrepBatchSopControlSample : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrepBatchSopControlSample",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AliquotInfoRequired = table.Column<bool>(type: "bit", nullable: false),
                    SampleWeightRequired = table.Column<bool>(type: "bit", nullable: false),
                    SopBatchPositionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ControlSampleOrder = table.Column<int>(type: "int", nullable: false),
                    PrepBatchSopId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Discriminator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrepBatchSopControlSample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrepBatchSopControlSample_BatchSop_PrepBatchSopId",
                        column: x => x.PrepBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample",
                columns: new[] { "PrepBatchSopId", "TypeName" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrepBatchSopControlSample");
        }
    }
}
