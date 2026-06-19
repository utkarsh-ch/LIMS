using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class StandardPrepLogFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "SopProcedureItem",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);


            migrationBuilder.AlterColumn<string>(
                name: "disc",
                table: "BatchObject",
                type: "nvarchar(34)",
                maxLength: 34,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(13)",
                oldMaxLength: 13);

            migrationBuilder.AddColumn<int>(
                name: "DurableLabAssetId",
                table: "BatchObject",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstrumentBatchObjectId",
                table: "BatchObject",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstrumentPeripheralType",
                table: "BatchObject",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_DurableLabAssetId",
                table: "BatchObject",
                column: "DurableLabAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_InstrumentBatchObjectId",
                table: "BatchObject",
                column: "InstrumentBatchObjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_BatchObject_InstrumentBatchObjectId",
                table: "BatchObject",
                column: "InstrumentBatchObjectId",
                principalTable: "BatchObject",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_LabAsset_DurableLabAssetId",
                table: "BatchObject",
                column: "DurableLabAssetId",
                principalTable: "LabAsset",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_BatchObject_InstrumentBatchObjectId",
                table: "BatchObject");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_LabAsset_DurableLabAssetId",
                table: "BatchObject");

            migrationBuilder.DropIndex(
                name: "IX_BatchObject_DurableLabAssetId",
                table: "BatchObject");

            migrationBuilder.DropIndex(
                name: "IX_BatchObject_InstrumentBatchObjectId",
                table: "BatchObject");

            migrationBuilder.DropColumn(
                name: "ExpiryDays",
                table: "BatchSop");

            migrationBuilder.DropColumn(
                name: "DurableLabAssetId",
                table: "BatchObject");

            migrationBuilder.DropColumn(
                name: "InstrumentBatchObjectId",
                table: "BatchObject");

            migrationBuilder.DropColumn(
                name: "InstrumentPeripheralType",
                table: "BatchObject");

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "SopProcedureItem",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "disc",
                table: "BatchObject",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(34)",
                oldMaxLength: 34);
        }
    }
}
