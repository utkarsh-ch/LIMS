using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class dbo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "SystemLog",
                schema: "ncl",
                newName: "SystemLog");

            migrationBuilder.RenameTable(
                name: "State",
                schema: "ncl",
                newName: "State");

            migrationBuilder.RenameTable(
                name: "SamplePanelAnalyte",
                schema: "ncl",
                newName: "SamplePanelAnalyte");

            migrationBuilder.RenameTable(
                name: "SamplePanel",
                schema: "ncl",
                newName: "SamplePanel");

            migrationBuilder.RenameTable(
                name: "Sample",
                schema: "ncl",
                newName: "Sample");

            migrationBuilder.RenameTable(
                name: "ReportFile",
                schema: "ncl",
                newName: "ReportFile");

            migrationBuilder.RenameTable(
                name: "ReplicateResult",
                schema: "ncl",
                newName: "ReplicateResult");

            migrationBuilder.RenameTable(
                name: "RawResult",
                schema: "ncl",
                newName: "RawResult");

            migrationBuilder.RenameTable(
                name: "RawDataFileError",
                schema: "ncl",
                newName: "RawDataFileError");

            migrationBuilder.RenameTable(
                name: "RawDataFile",
                schema: "ncl",
                newName: "RawDataFile");

            migrationBuilder.RenameTable(
                name: "PanelPanel",
                schema: "ncl",
                newName: "PanelPanel");

            migrationBuilder.RenameTable(
                name: "PanelAnalyte",
                schema: "ncl",
                newName: "PanelAnalyte");

            migrationBuilder.RenameTable(
                name: "Panel",
                schema: "ncl",
                newName: "Panel");

            migrationBuilder.RenameTable(
                name: "Manifest",
                schema: "ncl",
                newName: "Manifest");

            migrationBuilder.RenameTable(
                name: "LabLicense",
                schema: "ncl",
                newName: "LabLicense");

            migrationBuilder.RenameTable(
                name: "Lab",
                schema: "ncl",
                newName: "Lab");

            migrationBuilder.RenameTable(
                name: "ItemType",
                schema: "ncl",
                newName: "ItemType");

            migrationBuilder.RenameTable(
                name: "ItemCategory",
                schema: "ncl",
                newName: "ItemCategory");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyteLoq",
                schema: "ncl",
                newName: "InstrumentTypeAnalyteLoq");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyte",
                schema: "ncl",
                newName: "InstrumentTypeAnalyte");

            migrationBuilder.RenameTable(
                name: "InstrumentType",
                schema: "ncl",
                newName: "InstrumentType");

            migrationBuilder.RenameTable(
                name: "Instrument",
                schema: "ncl",
                newName: "Instrument");

            migrationBuilder.RenameTable(
                name: "FieldAuditLog",
                schema: "ncl",
                newName: "FieldAuditLog");

            migrationBuilder.RenameTable(
                name: "EraseMe",
                schema: "ncl",
                newName: "EraseMe");

            migrationBuilder.RenameTable(
                name: "ClientType",
                schema: "ncl",
                newName: "ClientType");

            migrationBuilder.RenameTable(
                name: "ClientLicense",
                schema: "ncl",
                newName: "ClientLicense");

            migrationBuilder.RenameTable(
                name: "Client",
                schema: "ncl",
                newName: "Client");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "ncl",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "ncl",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "ncl",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "ncl",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "ncl",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "ncl",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "ncl",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "AnalyteStateFileFormat",
                schema: "ncl",
                newName: "AnalyteStateFileFormat");

            migrationBuilder.RenameTable(
                name: "AnalyteLimit",
                schema: "ncl",
                newName: "AnalyteLimit");

            migrationBuilder.RenameTable(
                name: "AnalyteCoAFormat",
                schema: "ncl",
                newName: "AnalyteCoAFormat");

            migrationBuilder.RenameTable(
                name: "Analyte",
                schema: "ncl",
                newName: "Analyte");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ncl");

            migrationBuilder.RenameTable(
                name: "SystemLog",
                newName: "SystemLog",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "State",
                newName: "State",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "SamplePanelAnalyte",
                newName: "SamplePanelAnalyte",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "SamplePanel",
                newName: "SamplePanel",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Sample",
                newName: "Sample",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ReportFile",
                newName: "ReportFile",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ReplicateResult",
                newName: "ReplicateResult",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "RawResult",
                newName: "RawResult",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "RawDataFileError",
                newName: "RawDataFileError",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "RawDataFile",
                newName: "RawDataFile",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "PanelPanel",
                newName: "PanelPanel",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "PanelAnalyte",
                newName: "PanelAnalyte",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Panel",
                newName: "Panel",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Manifest",
                newName: "Manifest",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "LabLicense",
                newName: "LabLicense",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Lab",
                newName: "Lab",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ItemType",
                newName: "ItemType",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ItemCategory",
                newName: "ItemCategory",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyteLoq",
                newName: "InstrumentTypeAnalyteLoq",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyte",
                newName: "InstrumentTypeAnalyte",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "InstrumentType",
                newName: "InstrumentType",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Instrument",
                newName: "Instrument",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "FieldAuditLog",
                newName: "FieldAuditLog",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "EraseMe",
                newName: "EraseMe",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ClientType",
                newName: "ClientType",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ClientLicense",
                newName: "ClientLicense",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Client",
                newName: "Client",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "AspNetUserTokens",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "AspNetUsers",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "AspNetUserRoles",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "AspNetUserLogins",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "AspNetUserClaims",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "AspNetRoles",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "AspNetRoleClaims",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AnalyteStateFileFormat",
                newName: "AnalyteStateFileFormat",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AnalyteLimit",
                newName: "AnalyteLimit",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AnalyteCoAFormat",
                newName: "AnalyteCoAFormat",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Analyte",
                newName: "Analyte",
                newSchema: "ncl");
        }
    }
}
