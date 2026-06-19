using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class Uloq1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LoqPc",
                table: "SamplePanelAnalyte",
                newName: "LLoqPc");

            migrationBuilder.RenameColumn(
                name: "Loq",
                table: "SamplePanelAnalyte",
                newName: "LLoq");

            migrationBuilder.RenameColumn(
                name: "Loq",
                table: "ReplicateResult",
                newName: "LLoq");

            migrationBuilder.RenameColumn(
                name: "InstrumentLoq",
                table: "ReplicateResult",
                newName: "InstrumentLLoq");

            migrationBuilder.AddColumn<bool>(
                name: "ExceedsULoq",
                table: "SamplePanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "ULoq",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ULoqPc",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ExceedsUloq",
                table: "ReplicateResult",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "InstrumentULoq",
                table: "ReplicateResult",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ULoq",
                table: "ReplicateResult",
                type: "float",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExceedsULoq",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "LLoq",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "LLoqPc",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "ExceedsUloq",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "InstrumentLLoq",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "LLoq",
                table: "ReplicateResult");

            migrationBuilder.RenameColumn(
                name: "ULoqPc",
                table: "SamplePanelAnalyte",
                newName: "LoqPc");

            migrationBuilder.RenameColumn(
                name: "ULoq",
                table: "SamplePanelAnalyte",
                newName: "Loq");

            migrationBuilder.RenameColumn(
                name: "ULoq",
                table: "ReplicateResult",
                newName: "Loq");

            migrationBuilder.RenameColumn(
                name: "InstrumentULoq",
                table: "ReplicateResult",
                newName: "InstrumentLoq");
        }
    }
}
