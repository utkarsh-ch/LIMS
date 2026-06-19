using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class UpdateStateIdInManifestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        declare @labIdOhio int = (select id from lab where slug = 'NCTL')
        declare @labIdMich int = (select id from lab where slug = 'NCTLM')
        declare @stateIdOhio int = (select StateId from lab where id=@labIdOhio)
        declare @stateIdMich int = (select StateId from lab where id= @labIdMich)

        UPDATE Manifest set StateId =@stateIdOhio where LabId= @labIdOhio and StateId=0

        UPDATE Manifest set StateId =@stateIdMich where LabId= @labIdMich and StateId=0 ");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
