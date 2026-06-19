using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SopProcedures : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SopProcedure",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProcedureName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BatchSopId = table.Column<int>(type: "int", maxLength: 250, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopProcedure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopProcedure_BatchSop_BatchSopId",
                        column: x => x.BatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SopProcedureItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Order = table.Column<int>(type: "int", nullable: false),
                    ItemNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IndentLevel = table.Column<int>(type: "int", nullable: false),
                    SopProcedureId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopProcedureItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopProcedureItem_SopProcedure_SopProcedureId",
                        column: x => x.SopProcedureId,
                        principalTable: "SopProcedure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SopProcedure_BatchSopId",
                table: "SopProcedure",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_SopProcedureItem_SopProcedureId",
                table: "SopProcedureItem",
                column: "SopProcedureId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SopProcedureItem");

            migrationBuilder.DropTable(
                name: "SopProcedure");
        }
    }
}
