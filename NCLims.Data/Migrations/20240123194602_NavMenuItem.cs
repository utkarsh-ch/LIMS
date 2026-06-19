using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class NavMenuItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Link",
                table: "NavMenuItem",
                newName: "UrlArgs");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "NavMenuItem",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Url",
                table: "NavMenuItem");

            migrationBuilder.RenameColumn(
                name: "UrlArgs",
                table: "NavMenuItem",
                newName: "Link");
        }
    }
}
