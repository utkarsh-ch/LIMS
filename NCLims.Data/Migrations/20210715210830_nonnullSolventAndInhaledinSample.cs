using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class nonnullSolventAndInhaledinSample : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                update sample set solvent = 0 where solvent is null");

            migrationBuilder.Sql(@"
                update sample set inhaled = 0 where inhaled is null");

            migrationBuilder.AlterColumn<bool>(
                name: "Solvent",
                table: "Sample",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Inhaled",
                table: "Sample",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Client_ClientType_ClientTypeId",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_Client_ClientTypeId",
                table: "Client");

            migrationBuilder.AlterColumn<bool>(
                name: "Solvent",
                table: "Sample",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Inhaled",
                table: "Sample",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldDefaultValue: false);
        }
    }
}
