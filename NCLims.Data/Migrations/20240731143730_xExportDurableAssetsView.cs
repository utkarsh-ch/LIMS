using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class xExportDurableAssetsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

                CREATE OR ALTER VIEW [dbo].[xExportDurableAssets]
                AS
                SELECT        TOP (100) PERCENT la.NCTLId, lat.Name AS AssetTypeName, lat.Category, lat.Specification, la.LastCalibratedOn, la.NextCalibrationOn, la.SerialNr, la.Location, la.Manufacturer, la.Model, la.OutOfService, 
                                         caluser.UserName AS CalibrationCoordinator, owner.UserName AS AssetOwner, la.PurchasedOn, la.RetireOn, l.Slug
                FROM            dbo.LabAsset AS la INNER JOIN
                                         dbo.LabAssetType AS lat ON la.LabAssetTypeId = lat.Id INNER JOIN
                                         dbo.Lab AS l ON lat.LabId = l.Id LEFT OUTER JOIN
                                         dbo.AspNetUsers AS caluser ON la.CalibrationCoordinatorId = caluser.Id LEFT OUTER JOIN
                                         dbo.AspNetUsers AS owner ON la.AssetOwnerId = owner.Id
                WHERE        (la.disc = 'dur')
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View [dbo].[xExportDurableAssets]");
        }
    }
}
