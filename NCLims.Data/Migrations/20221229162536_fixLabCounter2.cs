using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class fixLabCounter2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[IncrementLabCounter](
                @labId int,
                @counterName nvarchar(50),
                @increment int
                )
                AS
                BEGIN
	                -- SET NOCOUNT ON added to prevent extra result sets from
	                -- interfering with SELECT statements.
	                SET NOCOUNT ON;
	                set transaction isolation level read committed
	                begin transaction 

	                if exists (select 1 
				                from labcounter with (updlock, holdlock)
				                where labid = @labid
				                and counterName = @counterName)

		                update labcounter 
		                set lastvalue += @increment,
                        datelastupdatedutc = getutcdate()
		                output inserted.Id, 
				                inserted.LastValue, 
				                inserted.CounterName, 
				                inserted.LabId,
				                inserted.DateLastUpdatedUtc,
                                inserted.CreatedOn,
                                inserted.ModifiedBy,
                                inserted.ModifiedOn,
                                inserted.Rowversion,
                                inserted.Active,
                                inserted.Deleted
		                where labid = @labid
		                and countername = @countername
	                else 
		                raiserror ('unknown countername',
					                18,
					                1)
	                commit
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
