using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class GetRidOfStrainsAndBrands : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sample_ItemBrand_ItemBrandId",
                table: "Sample");

            migrationBuilder.DropForeignKey(
                name: "FK_Sample_Strain_StrainId",
                table: "Sample");

            migrationBuilder.DropTable(
                name: "ItemBrand");

            migrationBuilder.DropTable(
                name: "Strain");

            migrationBuilder.DropIndex(
                name: "IX_Sample_ItemBrandId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_StrainId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ItemBrandId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "StrainId",
                table: "Sample");

            migrationBuilder.AddColumn<string>(
                name: "ItemBrand",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemCategoryId",
                table: "Sample",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Strain",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ItemCategoryId",
                table: "Sample",
                column: "ItemCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_ItemCategory_ItemCategoryId",
                table: "Sample",
                column: "ItemCategoryId",
                principalTable: "ItemCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sample_ItemCategory_ItemCategoryId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_ItemCategoryId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ItemBrand",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ItemCategoryId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "Strain",
                table: "Sample");

            migrationBuilder.AddColumn<int>(
                name: "ItemBrandId",
                table: "Sample",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StrainId",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ItemBrand",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ItemCategoryId = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemBrand", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemBrand_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemBrand_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Strain",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Strain", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Strain_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ItemBrandId",
                table: "Sample",
                column: "ItemBrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_StrainId",
                table: "Sample",
                column: "StrainId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrand_ClientId",
                table: "ItemBrand",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrand_ItemCategoryId",
                table: "ItemBrand",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrand_Name_ClientId",
                table: "ItemBrand",
                columns: new[] { "Name", "ClientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Strain_ClientId",
                table: "Strain",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Strain_Name_ClientId",
                table: "Strain",
                columns: new[] { "Name", "ClientId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_ItemBrand_ItemBrandId",
                table: "Sample",
                column: "ItemBrandId",
                principalTable: "ItemBrand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_Strain_StrainId",
                table: "Sample",
                column: "StrainId",
                principalTable: "Strain",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
