using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConsituents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyteConstituent_PanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.CreateTable(
                name: "SamplePanelAnalyteConstituent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    ChildSamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    Weighting = table.Column<double>(type: "float", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplePanelAnalyteConstituent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ChildSamplePanelAnalyteId",
                        column: x => x.ChildSamplePanelAnalyteId,
                        principalTable: "SamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_SamplePanelAnalyteId",
                        column: x => x.SamplePanelAnalyteId,
                        principalTable: "SamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_PanelAnalyteId_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                columns: new[] { "PanelAnalyteId", "ChildPanelAnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyteConstituent_ChildSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "ChildSamplePanelAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyteConstituent_SamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "SamplePanelAnalyteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SamplePanelAnalyteConstituent");

            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyteConstituent_PanelAnalyteId_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_PanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "PanelAnalyteId");
        }
    }
}
