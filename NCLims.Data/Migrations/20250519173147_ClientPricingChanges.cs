using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClientPricingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientPricing_Pricing_PricingId",
                table: "ClientPricing");

            migrationBuilder.DropTable(
                name: "Pricing");

            migrationBuilder.RenameColumn(
                name: "PricingId",
                table: "ClientPricing",
                newName: "PanelId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientPricing_PricingId",
                table: "ClientPricing",
                newName: "IX_ClientPricing_PanelId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientPricing_ClientId_PricingId",
                table: "ClientPricing",
                newName: "IX_ClientPricing_ClientId_PanelId");

            migrationBuilder.AddColumn<double>(
                name: "MinimumSampleSize",
                table: "Panel",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Panel",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientPricing_Panel_PanelId",
                table: "ClientPricing",
                column: "PanelId",
                principalTable: "Panel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientPricing_Panel_PanelId",
                table: "ClientPricing");

            migrationBuilder.DropColumn(
                name: "MinimumSampleSize",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Panel");

            migrationBuilder.RenameColumn(
                name: "PanelId",
                table: "ClientPricing",
                newName: "PricingId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientPricing_PanelId",
                table: "ClientPricing",
                newName: "IX_ClientPricing_PricingId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientPricing_ClientId_PanelId",
                table: "ClientPricing",
                newName: "IX_ClientPricing_ClientId_PricingId");

            migrationBuilder.CreateTable(
                name: "Pricing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PanelId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    MinSampleSize = table.Column<double>(type: "float", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pricing", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pricing_Panel_PanelId",
                        column: x => x.PanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pricing_PanelId",
                table: "Pricing",
                column: "PanelId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientPricing_Pricing_PricingId",
                table: "ClientPricing",
                column: "PricingId",
                principalTable: "Pricing",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
