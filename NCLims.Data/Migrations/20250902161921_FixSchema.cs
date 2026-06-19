using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "UserLab",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "UserLab",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "UserLab",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "UserLab",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "UserLab",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "UserLab",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "UserDoC",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "UserDoC",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "UserDoC",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "UserDoC",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "UserDoC",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "UserDoC",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "DoCType",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "DoCType",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "DoCType",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "DoCType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "DoCType",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "DoCType",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ClientPricing",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ClientPricing",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ClientPricing",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "ClientPricing",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            // Add shadow columns to SopProcedure table
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure 
                ADD CreatedOn datetime2 NOT NULL CONSTRAINT DF_SopProcedure_CreatedOn DEFAULT getutcdate();");

            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure 
                ADD ModifiedOn datetime2 NOT NULL CONSTRAINT DF_SopProcedure_ModifiedOn DEFAULT getutcdate();");

            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure 
                ADD ModifiedBy int NULL;");

            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure 
                ADD Rowversion rowversion NULL;");

            // Add shadow columns to SopProcedureItem table
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem 
                ADD CreatedOn datetime2 NOT NULL CONSTRAINT DF_SopProcedureItem_CreatedOn DEFAULT getutcdate();");

            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem 
                ADD ModifiedOn datetime2 NOT NULL CONSTRAINT DF_SopProcedureItem_ModifiedOn DEFAULT getutcdate();");

            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem 
                ADD ModifiedBy int NULL;");

            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem 
                ADD Rowversion rowversion NULL;");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "UserLab");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "UserLab");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "UserLab");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "UserLab");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "UserDoC");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "UserDoC");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "UserDoC");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "UserDoC");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "DoCType");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "DoCType");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "DoCType");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "DoCType");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ClientPricing");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ClientPricing");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ClientPricing");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "ClientPricing");

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "UserLab",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "UserLab",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "UserDoC",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "UserDoC",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "DoCType",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "DoCType",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            // Remove constraints first for SopProcedure
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP CONSTRAINT IF EXISTS DF_SopProcedure_CreatedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP CONSTRAINT IF EXISTS DF_SopProcedure_ModifiedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP CONSTRAINT IF EXISTS DF_SopProcedure_Active;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP CONSTRAINT IF EXISTS DF_SopProcedure_Deleted;");

            // Remove columns from SopProcedure
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP COLUMN IF EXISTS CreatedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP COLUMN IF EXISTS ModifiedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP COLUMN IF EXISTS ModifiedBy;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedure DROP COLUMN IF EXISTS Rowversion;");

            // Remove constraints first for SopProcedureItem
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP CONSTRAINT IF EXISTS DF_SopProcedureItem_CreatedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP CONSTRAINT IF EXISTS DF_SopProcedureItem_ModifiedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP CONSTRAINT IF EXISTS DF_SopProcedureItem_Active;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP CONSTRAINT IF EXISTS DF_SopProcedureItem_Deleted;");

            // Remove columns from SopProcedureItem
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP COLUMN IF EXISTS CreatedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP COLUMN IF EXISTS ModifiedOn;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP COLUMN IF EXISTS ModifiedBy;");
            migrationBuilder.Sql(@"
                ALTER TABLE SopProcedureItem DROP COLUMN IF EXISTS Rowversion;");

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Client",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Client_StateId",
                table: "Client",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Client_State_StateId",
                table: "Client",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
