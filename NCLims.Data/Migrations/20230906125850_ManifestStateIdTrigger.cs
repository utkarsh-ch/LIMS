using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ManifestStateIdTrigger : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                -- =============================================
                -- Author:		Utkarsh Choudhary
                -- Create date: 28 Aug 2023
                -- Description:	Update stateId column on the basis of Labid
                -- =============================================
                CREATE   TRIGGER [dbo].[Trigger_InsertUpdateStateId]
                   ON  [dbo].[Manifest] 
                   AFTER INSERT, UPDATE
                AS 
                BEGIN

	                SET NOCOUNT ON;

	                   UPDATE m
	                   SET StateId = l.StateId
	                   FROM Manifest m 
	                   INNER JOIN inserted i on i.Id = m.Id
	                   INNER JOIN Lab l on l.Id = i.LabId 

                END 
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                drop trigger if exists [dbo].[Trigger_InsertUpdateStateId];
            ");
        }
    }
}
