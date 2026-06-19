using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class LabCounterSproc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                -- =============================================
                -- Author:		Dudley Chapman
                -- Create date: 8/13/2020
                -- Description:	Increments a lab specific counter by the given increment in a thread save manner.
                --
                -- https://michaeljswart.com/2011/09/mythbusting-concurrent-updateinsert-solutions/
                --   Method 4: Increased Isolation + Fine Tuning Locks
                -- Updated to use code from comment #11 in the above link.
                -- =============================================
                CREATE PROCEDURE [dbo].[IncrementLabCounter](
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
				                inserted.DateLastUpdatedUtc
		                where labid = @labid
		                and countername = @countername
	                else 
		                raiserror ('unknown countername',
					                18,
					                1)
	                commit
                END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE [dbo].[IncrementLabCounter]");
        }
    }
}
