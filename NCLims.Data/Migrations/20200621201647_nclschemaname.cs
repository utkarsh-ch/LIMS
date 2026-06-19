using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class nclschemaname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ncl");

            migrationBuilder.RenameTable(
                name: "SystemLog",
                schema: "nclims",
                newName: "SystemLog",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "State",
                schema: "nclims",
                newName: "State",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "SamplePanelAnalyte",
                schema: "nclims",
                newName: "SamplePanelAnalyte",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "SamplePanel",
                schema: "nclims",
                newName: "SamplePanel",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Sample",
                schema: "nclims",
                newName: "Sample",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ReportFile",
                schema: "nclims",
                newName: "ReportFile",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ReplicateResult",
                schema: "nclims",
                newName: "ReplicateResult",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "RawResult",
                schema: "nclims",
                newName: "RawResult",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "RawDataFileError",
                schema: "nclims",
                newName: "RawDataFileError",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "RawDataFile",
                schema: "nclims",
                newName: "RawDataFile",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "PanelPanel",
                schema: "nclims",
                newName: "PanelPanel",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "PanelAnalyte",
                schema: "nclims",
                newName: "PanelAnalyte",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Panel",
                schema: "nclims",
                newName: "Panel",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Manifest",
                schema: "nclims",
                newName: "Manifest",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "LabLicense",
                schema: "nclims",
                newName: "LabLicense",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Lab",
                schema: "nclims",
                newName: "Lab",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ItemType",
                schema: "nclims",
                newName: "ItemType",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ItemCategory",
                schema: "nclims",
                newName: "ItemCategory",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyteLoq",
                schema: "nclims",
                newName: "InstrumentTypeAnalyteLoq",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyte",
                schema: "nclims",
                newName: "InstrumentTypeAnalyte",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "InstrumentType",
                schema: "nclims",
                newName: "InstrumentType",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Instrument",
                schema: "nclims",
                newName: "Instrument",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "FieldAuditLog",
                schema: "nclims",
                newName: "FieldAuditLog",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "EraseMe",
                schema: "nclims",
                newName: "EraseMe",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ClientType",
                schema: "nclims",
                newName: "ClientType",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "ClientLicense",
                schema: "nclims",
                newName: "ClientLicense",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Client",
                schema: "nclims",
                newName: "Client",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "nclims",
                newName: "AspNetUserTokens",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "nclims",
                newName: "AspNetUsers",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "nclims",
                newName: "AspNetUserRoles",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "nclims",
                newName: "AspNetUserLogins",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "nclims",
                newName: "AspNetUserClaims",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "nclims",
                newName: "AspNetRoles",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "nclims",
                newName: "AspNetRoleClaims",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AnalyteStateFileFormat",
                schema: "nclims",
                newName: "AnalyteStateFileFormat",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AnalyteLimit",
                schema: "nclims",
                newName: "AnalyteLimit",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "AnalyteCoAFormat",
                schema: "nclims",
                newName: "AnalyteCoAFormat",
                newSchema: "ncl");

            migrationBuilder.RenameTable(
                name: "Analyte",
                schema: "nclims",
                newName: "Analyte",
                newSchema: "ncl");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "nclims");

            migrationBuilder.RenameTable(
                name: "SystemLog",
                schema: "ncl",
                newName: "SystemLog",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "State",
                schema: "ncl",
                newName: "State",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "SamplePanelAnalyte",
                schema: "ncl",
                newName: "SamplePanelAnalyte",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "SamplePanel",
                schema: "ncl",
                newName: "SamplePanel",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Sample",
                schema: "ncl",
                newName: "Sample",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ReportFile",
                schema: "ncl",
                newName: "ReportFile",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ReplicateResult",
                schema: "ncl",
                newName: "ReplicateResult",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "RawResult",
                schema: "ncl",
                newName: "RawResult",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "RawDataFileError",
                schema: "ncl",
                newName: "RawDataFileError",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "RawDataFile",
                schema: "ncl",
                newName: "RawDataFile",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "PanelPanel",
                schema: "ncl",
                newName: "PanelPanel",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "PanelAnalyte",
                schema: "ncl",
                newName: "PanelAnalyte",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Panel",
                schema: "ncl",
                newName: "Panel",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Manifest",
                schema: "ncl",
                newName: "Manifest",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "LabLicense",
                schema: "ncl",
                newName: "LabLicense",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Lab",
                schema: "ncl",
                newName: "Lab",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ItemType",
                schema: "ncl",
                newName: "ItemType",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ItemCategory",
                schema: "ncl",
                newName: "ItemCategory",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyteLoq",
                schema: "ncl",
                newName: "InstrumentTypeAnalyteLoq",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyte",
                schema: "ncl",
                newName: "InstrumentTypeAnalyte",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "InstrumentType",
                schema: "ncl",
                newName: "InstrumentType",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Instrument",
                schema: "ncl",
                newName: "Instrument",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "FieldAuditLog",
                schema: "ncl",
                newName: "FieldAuditLog",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "EraseMe",
                schema: "ncl",
                newName: "EraseMe",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ClientType",
                schema: "ncl",
                newName: "ClientType",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ClientLicense",
                schema: "ncl",
                newName: "ClientLicense",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Client",
                schema: "ncl",
                newName: "Client",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "ncl",
                newName: "AspNetUserTokens",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "ncl",
                newName: "AspNetUsers",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "ncl",
                newName: "AspNetUserRoles",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "ncl",
                newName: "AspNetUserLogins",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "ncl",
                newName: "AspNetUserClaims",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "ncl",
                newName: "AspNetRoles",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "ncl",
                newName: "AspNetRoleClaims",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AnalyteStateFileFormat",
                schema: "ncl",
                newName: "AnalyteStateFileFormat",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AnalyteLimit",
                schema: "ncl",
                newName: "AnalyteLimit",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AnalyteCoAFormat",
                schema: "ncl",
                newName: "AnalyteCoAFormat",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Analyte",
                schema: "ncl",
                newName: "Analyte",
                newSchema: "nclims");
        }
    }
}
