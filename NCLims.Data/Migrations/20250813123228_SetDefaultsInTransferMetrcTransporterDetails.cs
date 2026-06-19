using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class SetDefaultsInTransferMetrcTransporterDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add default values for Active and Deleted columns
            migrationBuilder.Sql(@"
                ALTER TABLE TransferMetrcTransporterDetails 
                ADD CONSTRAINT DF_TransferMetrcTransporterDetails_Active DEFAULT 1 FOR Active;
                
                ALTER TABLE TransferMetrcTransporterDetails 
                ADD CONSTRAINT DF_TransferMetrcTransporterDetails_Deleted DEFAULT 0 FOR Deleted;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove default value constraints
            migrationBuilder.Sql(@"
                ALTER TABLE TransferMetrcTransporterDetails 
                DROP CONSTRAINT DF_TransferMetrcTransporterDetails_Active;
                
                ALTER TABLE TransferMetrcTransporterDetails 
                DROP CONSTRAINT DF_TransferMetrcTransporterDetails_Deleted;
            ");
        }
    }
}
