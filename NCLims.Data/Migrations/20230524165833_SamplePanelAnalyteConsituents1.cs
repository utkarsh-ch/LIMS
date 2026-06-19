using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConsituents1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_PanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ChildSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent");

            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_SamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent");

            migrationBuilder.RenameColumn(
                name: "SamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "ConstituentSamplePanelAnalyteId");

            migrationBuilder.RenameColumn(
                name: "ChildSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "ComputedSamplePanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_SamplePanelAnalyteConstituent_SamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "IX_SamplePanelAnalyteConstituent_ConstituentSamplePanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_SamplePanelAnalyteConstituent_ChildSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "IX_SamplePanelAnalyteConstituent_ComputedSamplePanelAnalyteId");

            migrationBuilder.RenameColumn(
                name: "PanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "ComputedPanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelAnalyteConstituent_PanelAnalyteId_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ChildPanelAnalyteId");

            migrationBuilder.AddForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_ComputedPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "ComputedPanelAnalyteId",
                principalTable: "PanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ComputedSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "ComputedSamplePanelAnalyteId",
                principalTable: "SamplePanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ConstituentSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "ConstituentSamplePanelAnalyteId",
                principalTable: "SamplePanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_ComputedPanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ComputedSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent");

            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ConstituentSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent");

            migrationBuilder.RenameColumn(
                name: "ConstituentSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "SamplePanelAnalyteId");

            migrationBuilder.RenameColumn(
                name: "ComputedSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "ChildSamplePanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_SamplePanelAnalyteConstituent_ConstituentSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "IX_SamplePanelAnalyteConstituent_SamplePanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_SamplePanelAnalyteConstituent_ComputedSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                newName: "IX_SamplePanelAnalyteConstituent_ChildSamplePanelAnalyteId");

            migrationBuilder.RenameColumn(
                name: "ComputedPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "PanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "IX_PanelAnalyteConstituent_PanelAnalyteId_ChildPanelAnalyteId");

            migrationBuilder.AddForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_PanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "PanelAnalyteId",
                principalTable: "PanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ChildSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "ChildSamplePanelAnalyteId",
                principalTable: "SamplePanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_SamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "SamplePanelAnalyteId",
                principalTable: "SamplePanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
