using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReagentPrepLogStuff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batch_BatchSop_StandardsPrepLogBatchSopId",
                table: "Batch");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_LabAsset_InstrumentId",
                table: "BatchObject");

            migrationBuilder.RenameColumn(
                name: "StandardsPrepLogSopId",
                table: "Batch",
                newName: "ReagentPrepLogSopId");

            migrationBuilder.RenameColumn(
                name: "StandardsPrepLogBatchSopId",
                table: "Batch",
                newName: "ReagentPrepLogBatchSopId");

            migrationBuilder.RenameIndex(
                name: "IX_Batch_StandardsPrepLogBatchSopId",
                table: "Batch",
                newName: "IX_Batch_ReagentPrepLogBatchSopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Batch_BatchSop_ReagentPrepLogBatchSopId",
                table: "Batch",
                column: "ReagentPrepLogBatchSopId",
                principalTable: "BatchSop",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_Instrument_InstrumentId",
                table: "BatchObject",
                column: "InstrumentId",
                principalTable: "Instrument",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batch_BatchSop_ReagentPrepLogBatchSopId",
                table: "Batch");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_Instrument_InstrumentId",
                table: "BatchObject");

            migrationBuilder.RenameColumn(
                name: "ReagentPrepLogSopId",
                table: "Batch",
                newName: "StandardsPrepLogSopId");

            migrationBuilder.RenameColumn(
                name: "ReagentPrepLogBatchSopId",
                table: "Batch",
                newName: "StandardsPrepLogBatchSopId");

            migrationBuilder.RenameIndex(
                name: "IX_Batch_ReagentPrepLogBatchSopId",
                table: "Batch",
                newName: "IX_Batch_StandardsPrepLogBatchSopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Batch_BatchSop_StandardsPrepLogBatchSopId",
                table: "Batch",
                column: "StandardsPrepLogBatchSopId",
                principalTable: "BatchSop",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_LabAsset_InstrumentId",
                table: "BatchObject",
                column: "InstrumentId",
                principalTable: "LabAsset",
                principalColumn: "Id");
        }
    }
}
