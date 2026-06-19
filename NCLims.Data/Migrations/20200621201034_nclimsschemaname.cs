using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class nclimsschemaname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "nclims");

            migrationBuilder.RenameTable(
                name: "SystemLog",
                newName: "SystemLog",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "State",
                newName: "State",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "SamplePanelAnalyte",
                newName: "SamplePanelAnalyte",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "SamplePanel",
                newName: "SamplePanel",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Sample",
                newName: "Sample",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ReportFile",
                newName: "ReportFile",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ReplicateResult",
                newName: "ReplicateResult",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "RawResult",
                newName: "RawResult",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "RawDataFileError",
                newName: "RawDataFileError",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "RawDataFile",
                newName: "RawDataFile",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "PanelPanel",
                newName: "PanelPanel",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "PanelAnalyte",
                newName: "PanelAnalyte",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Panel",
                newName: "Panel",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Manifest",
                newName: "Manifest",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "LabLicense",
                newName: "LabLicense",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Lab",
                newName: "Lab",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ItemType",
                newName: "ItemType",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ItemCategory",
                newName: "ItemCategory",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyteLoq",
                newName: "InstrumentTypeAnalyteLoq",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyte",
                newName: "InstrumentTypeAnalyte",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "InstrumentType",
                newName: "InstrumentType",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Instrument",
                newName: "Instrument",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "FieldAuditLog",
                newName: "FieldAuditLog",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "EraseMe",
                newName: "EraseMe",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ClientType",
                newName: "ClientType",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "ClientLicense",
                newName: "ClientLicense",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Client",
                newName: "Client",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "AspNetUserTokens",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "AspNetUsers",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "AspNetUserRoles",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "AspNetUserLogins",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "AspNetUserClaims",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "AspNetRoles",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "AspNetRoleClaims",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AnalyteStateFileFormat",
                newName: "AnalyteStateFileFormat",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AnalyteLimit",
                newName: "AnalyteLimit",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "AnalyteCoAFormat",
                newName: "AnalyteCoAFormat",
                newSchema: "nclims");

            migrationBuilder.RenameTable(
                name: "Analyte",
                newName: "Analyte",
                newSchema: "nclims");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "SystemLog",
                schema: "nclims",
                newName: "SystemLog");

            migrationBuilder.RenameTable(
                name: "State",
                schema: "nclims",
                newName: "State");

            migrationBuilder.RenameTable(
                name: "SamplePanelAnalyte",
                schema: "nclims",
                newName: "SamplePanelAnalyte");

            migrationBuilder.RenameTable(
                name: "SamplePanel",
                schema: "nclims",
                newName: "SamplePanel");

            migrationBuilder.RenameTable(
                name: "Sample",
                schema: "nclims",
                newName: "Sample");

            migrationBuilder.RenameTable(
                name: "ReportFile",
                schema: "nclims",
                newName: "ReportFile");

            migrationBuilder.RenameTable(
                name: "ReplicateResult",
                schema: "nclims",
                newName: "ReplicateResult");

            migrationBuilder.RenameTable(
                name: "RawResult",
                schema: "nclims",
                newName: "RawResult");

            migrationBuilder.RenameTable(
                name: "RawDataFileError",
                schema: "nclims",
                newName: "RawDataFileError");

            migrationBuilder.RenameTable(
                name: "RawDataFile",
                schema: "nclims",
                newName: "RawDataFile");

            migrationBuilder.RenameTable(
                name: "PanelPanel",
                schema: "nclims",
                newName: "PanelPanel");

            migrationBuilder.RenameTable(
                name: "PanelAnalyte",
                schema: "nclims",
                newName: "PanelAnalyte");

            migrationBuilder.RenameTable(
                name: "Panel",
                schema: "nclims",
                newName: "Panel");

            migrationBuilder.RenameTable(
                name: "Manifest",
                schema: "nclims",
                newName: "Manifest");

            migrationBuilder.RenameTable(
                name: "LabLicense",
                schema: "nclims",
                newName: "LabLicense");

            migrationBuilder.RenameTable(
                name: "Lab",
                schema: "nclims",
                newName: "Lab");

            migrationBuilder.RenameTable(
                name: "ItemType",
                schema: "nclims",
                newName: "ItemType");

            migrationBuilder.RenameTable(
                name: "ItemCategory",
                schema: "nclims",
                newName: "ItemCategory");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyteLoq",
                schema: "nclims",
                newName: "InstrumentTypeAnalyteLoq");

            migrationBuilder.RenameTable(
                name: "InstrumentTypeAnalyte",
                schema: "nclims",
                newName: "InstrumentTypeAnalyte");

            migrationBuilder.RenameTable(
                name: "InstrumentType",
                schema: "nclims",
                newName: "InstrumentType");

            migrationBuilder.RenameTable(
                name: "Instrument",
                schema: "nclims",
                newName: "Instrument");

            migrationBuilder.RenameTable(
                name: "FieldAuditLog",
                schema: "nclims",
                newName: "FieldAuditLog");

            migrationBuilder.RenameTable(
                name: "EraseMe",
                schema: "nclims",
                newName: "EraseMe");

            migrationBuilder.RenameTable(
                name: "ClientType",
                schema: "nclims",
                newName: "ClientType");

            migrationBuilder.RenameTable(
                name: "ClientLicense",
                schema: "nclims",
                newName: "ClientLicense");

            migrationBuilder.RenameTable(
                name: "Client",
                schema: "nclims",
                newName: "Client");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "nclims",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "nclims",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "nclims",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "nclims",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "nclims",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "nclims",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "nclims",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "AnalyteStateFileFormat",
                schema: "nclims",
                newName: "AnalyteStateFileFormat");

            migrationBuilder.RenameTable(
                name: "AnalyteLimit",
                schema: "nclims",
                newName: "AnalyteLimit");

            migrationBuilder.RenameTable(
                name: "AnalyteCoAFormat",
                schema: "nclims",
                newName: "AnalyteCoAFormat");

            migrationBuilder.RenameTable(
                name: "Analyte",
                schema: "nclims",
                newName: "Analyte");
        }
    }
}
