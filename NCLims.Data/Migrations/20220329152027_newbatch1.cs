using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class newbatch1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_SopField_SopFieldId",
                schema: "newbatch",
                table: "BatchObject",
                column: "SopFieldId",
                principalSchema: "newbatch",
                principalTable: "SopField",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_SopField_SopFieldId",
                schema: "newbatch",
                table: "BatchObject");
        }
    }
}
