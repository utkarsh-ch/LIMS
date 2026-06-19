using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class InstrumentFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentFile_AspNetUsers_ApplicationUserId",
                table: "InstrumentFile");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentFile_FileStorage_FileStorageId",
                table: "InstrumentFile");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentSample_AssayRequest_AssayRequestId",
                table: "InstrumentSample");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentSample_Batch_PrepBatchId",
                table: "InstrumentSample");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentSample_PrepBatchId",
                table: "InstrumentSample");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentFile_FileStorageId",
                table: "InstrumentFile");

            migrationBuilder.DropColumn(
                name: "AssayRequestNr",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "PrepBatchId",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "PrepBatchNr",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "FileStorageId",
                table: "InstrumentFile");

            migrationBuilder.AlterColumn<double>(
                name: "MeasuredResult",
                table: "InstrumentSampleAnalyte",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "Mass",
                table: "InstrumentSampleAnalyte",
                type: "float",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RawMeasuredResult",
                table: "InstrumentSampleAnalyte",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssayRequestId",
                table: "InstrumentSample",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "AcquiredOn",
                table: "InstrumentSample",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "ApplicationUserId",
                table: "InstrumentFile",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "InstrumentFileId",
                table: "FileStorage",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_InstrumentFileId",
                table: "FileStorage",
                column: "InstrumentFileId",
                unique: true,
                filter: "[InstrumentFileId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_FileStorage_InstrumentFile_InstrumentFileId",
                table: "FileStorage",
                column: "InstrumentFileId",
                principalTable: "InstrumentFile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentFile_AspNetUsers_ApplicationUserId",
                table: "InstrumentFile",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentSample_AssayRequest_AssayRequestId",
                table: "InstrumentSample",
                column: "AssayRequestId",
                principalTable: "AssayRequest",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileStorage_InstrumentFile_InstrumentFileId",
                table: "FileStorage");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentFile_AspNetUsers_ApplicationUserId",
                table: "InstrumentFile");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentSample_AssayRequest_AssayRequestId",
                table: "InstrumentSample");

            migrationBuilder.DropIndex(
                name: "IX_FileStorage_InstrumentFileId",
                table: "FileStorage");

            migrationBuilder.DropColumn(
                name: "RawMeasuredResult",
                table: "InstrumentSampleAnalyte");

            migrationBuilder.DropColumn(
                name: "AcquiredOn",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "InstrumentFileId",
                table: "FileStorage");

            migrationBuilder.AlterColumn<string>(
                name: "MeasuredResult",
                table: "InstrumentSampleAnalyte",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<string>(
                name: "Mass",
                table: "InstrumentSampleAnalyte",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssayRequestId",
                table: "InstrumentSample",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssayRequestNr",
                table: "InstrumentSample",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrepBatchId",
                table: "InstrumentSample",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PrepBatchNr",
                table: "InstrumentSample",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ApplicationUserId",
                table: "InstrumentFile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FileStorageId",
                table: "InstrumentFile",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSample_PrepBatchId",
                table: "InstrumentSample",
                column: "PrepBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentFile_FileStorageId",
                table: "InstrumentFile",
                column: "FileStorageId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentFile_AspNetUsers_ApplicationUserId",
                table: "InstrumentFile",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentFile_FileStorage_FileStorageId",
                table: "InstrumentFile",
                column: "FileStorageId",
                principalTable: "FileStorage",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentSample_AssayRequest_AssayRequestId",
                table: "InstrumentSample",
                column: "AssayRequestId",
                principalTable: "AssayRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentSample_Batch_PrepBatchId",
                table: "InstrumentSample",
                column: "PrepBatchId",
                principalTable: "Batch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
