using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class nonNullableInhaleAndSolvent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AlterColumn<bool>(
            //    name: "Solvent",
            //    table: "Sample",
            //    nullable: false,
            //    oldClrType: typeof(bool),
            //    oldType: "bit",
            //    oldNullable: true,
            //    defaultValueSql: "0");

            //migrationBuilder.AlterColumn<bool>(
            //    name: "Inhaled",
            //    table: "Sample",
            //    nullable: false,
            //    oldClrType: typeof(bool),
            //    oldType: "bit",
            //    oldNullable: true,
            //    defaultValueSql: "0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "Solvent",
                table: "Sample",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<bool>(
                name: "Inhaled",
                table: "Sample",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool));
        }
    }
}
