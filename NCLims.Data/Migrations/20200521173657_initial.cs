using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EraseMe",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EraseMe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FieldAuditLog",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    TableName = table.Column<string>(nullable: true),
                    EntityName = table.Column<string>(nullable: true),
                    KeyValues = table.Column<string>(nullable: true),
                    Action = table.Column<string>(nullable: true),
                    User = table.Column<string>(nullable: true),
                    ActionOn = table.Column<DateTime>(nullable: false),
                    OldValues = table.Column<string>(nullable: true),
                    NewValues = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldAuditLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "State",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    IsDefault = table.Column<bool>(nullable: false),
                    Abbreviation = table.Column<string>(maxLength: 2, nullable: false),
                    RegulationName = table.Column<string>(maxLength: 150, nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_State", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemLog",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(nullable: true),
                    MessageTemplate = table.Column<string>(nullable: true),
                    Level = table.Column<string>(maxLength: 128, nullable: true),
                    TimeStamp = table.Column<DateTime>(nullable: false),
                    Exception = table.Column<string>(nullable: true),
                    Properties = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: false),
                    UserName = table.Column<string>(maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true),
                    RoleId1 = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId1",
                        column: x => x.RoleId1,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 250, nullable: false),
                    StateId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemType_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lab",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 250, nullable: false),
                    LabToken = table.Column<Guid>(nullable: false),
                    StateId = table.Column<int>(nullable: false),
                    MarijuanaCoAUnc = table.Column<string>(nullable: true),
                    MarijuanaCoAWatermarkUnc = table.Column<string>(nullable: true),
                    ReportUnc = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lab", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lab_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemCategory",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ItemTypeId = table.Column<int>(nullable: false),
                    StateId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCategory_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemCategory_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false),
                    EmployeeId = table.Column<string>(nullable: true),
                    Signature = table.Column<byte[]>(nullable: true),
                    LabId = table.Column<int>(nullable: true),
                    FirstName = table.Column<string>(maxLength: 125, nullable: true),
                    LastName = table.Column<string>(maxLength: 125, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    ContactFirstName = table.Column<string>(maxLength: 150, nullable: false),
                    ContactLastName = table.Column<string>(maxLength: 150, nullable: false),
                    Address1 = table.Column<string>(maxLength: 150, nullable: false),
                    Address2 = table.Column<string>(maxLength: 150, nullable: true),
                    City = table.Column<string>(maxLength: 150, nullable: false),
                    PostalCode = table.Column<string>(maxLength: 150, nullable: false),
                    Phone = table.Column<string>(maxLength: 150, nullable: true),
                    Email = table.Column<string>(maxLength: 150, nullable: false),
                    Level = table.Column<int>(nullable: true),
                    License = table.Column<string>(nullable: true),
                    StateId = table.Column<int>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    ClientTypeId = table.Column<int>(nullable: false),
                    Logo = table.Column<byte[]>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Client_ClientType_ClientTypeId",
                        column: x => x.ClientTypeId,
                        principalTable: "ClientType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Client_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Client_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstrumentType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    MeasurementType = table.Column<string>(nullable: true),
                    DataFolder = table.Column<string>(nullable: true),
                    InstrumentLoq = table.Column<double>(nullable: true),
                    UnitType = table.Column<int>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    InstrumentFileParser = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentType_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabLicense",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    LicenseNumber = table.Column<string>(maxLength: 150, nullable: false),
                    StateId = table.Column<int>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabLicense", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabLicense_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabLicense_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sop",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sop_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true),
                    UserId1 = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: false),
                    UserId1 = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(nullable: false),
                    RoleId = table.Column<int>(nullable: false),
                    UserId1 = table.Column<int>(nullable: true),
                    RoleId1 = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId1",
                        column: x => x.RoleId1,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(nullable: false),
                    LoginProvider = table.Column<string>(maxLength: 128, nullable: false),
                    Name = table.Column<string>(maxLength: 128, nullable: false),
                    Value = table.Column<string>(nullable: true),
                    UserId1 = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientLicense",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    LicenseType = table.Column<string>(maxLength: 150, nullable: false),
                    LicenseNumber = table.Column<string>(maxLength: 150, nullable: false),
                    StateId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientLicense", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientLicense_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientLicense_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemBrand",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    StateIdNumber = table.Column<string>(maxLength: 150, nullable: false),
                    ItemCategoryId = table.Column<int>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemBrand", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemBrand_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemBrand_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Manifest",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    MetrcManifestId = table.Column<string>(maxLength: 50, nullable: true),
                    ReceivedOn = table.Column<DateTime>(nullable: false),
                    NeededBy = table.Column<DateTime>(nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manifest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Manifest_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Strain",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    ClientId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Strain", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Strain_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Instrument",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instrument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Instrument_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Instrument_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PanelType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    CannabinoidPanel = table.Column<bool>(nullable: false),
                    SignificantDigits = table.Column<int>(nullable: false),
                    SopId = table.Column<int>(nullable: true),
                    LabId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PanelType_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PanelType_Sop_SopId",
                        column: x => x.SopId,
                        principalTable: "Sop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sample",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    SampleNumber = table.Column<int>(nullable: false),
                    MetrcPackageId = table.Column<string>(maxLength: 50, nullable: true),
                    MetrcBatchId = table.Column<string>(maxLength: 50, nullable: true),
                    PercentMoisture = table.Column<double>(nullable: true),
                    Image = table.Column<byte[]>(nullable: true),
                    StrainId = table.Column<int>(nullable: false),
                    ItemBrandId = table.Column<int>(nullable: false),
                    ManifestId = table.Column<int>(nullable: false),
                    Location = table.Column<int>(nullable: false),
                    AnalyzedBy = table.Column<string>(nullable: true),
                    NeededBy = table.Column<DateTime>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sample_ItemBrand_ItemBrandId",
                        column: x => x.ItemBrandId,
                        principalTable: "ItemBrand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sample_Manifest_ManifestId",
                        column: x => x.ManifestId,
                        principalTable: "Manifest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sample_Strain_StrainId",
                        column: x => x.StrainId,
                        principalTable: "Strain",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Analyte",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    CoAName = table.Column<string>(maxLength: 150, nullable: true),
                    CoAOrder = table.Column<int>(nullable: false),
                    CoABoldStyle = table.Column<bool>(nullable: false),
                    PanelTypeId = table.Column<int>(nullable: false),
                    Computed = table.Column<bool>(nullable: false),
                    Coeff1 = table.Column<double>(nullable: true),
                    Analyte1Id = table.Column<int>(nullable: true),
                    Coeff2 = table.Column<double>(nullable: true),
                    Analyte2Id = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Analyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Analyte_Analyte_Analyte1Id",
                        column: x => x.Analyte1Id,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Analyte_Analyte_Analyte2Id",
                        column: x => x.Analyte2Id,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Analyte_PanelType_PanelTypeId",
                        column: x => x.PanelTypeId,
                        principalTable: "PanelType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Panel",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    PanelTypeId = table.Column<int>(nullable: true),
                    IsComposite = table.Column<bool>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true),
                    SopId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Panel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Panel_PanelType_PanelTypeId",
                        column: x => x.PanelTypeId,
                        principalTable: "PanelType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Panel_Sop_SopId",
                        column: x => x.SopId,
                        principalTable: "Sop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RawDataFile",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    FullFilePath = table.Column<string>(maxLength: 250, nullable: false),
                    FileCreatedOn = table.Column<DateTime>(nullable: false),
                    ImportedOn = table.Column<DateTime>(nullable: false),
                    Processed = table.Column<bool>(nullable: false),
                    Error = table.Column<bool>(nullable: false),
                    Qc = table.Column<bool>(nullable: false),
                    FinalDilutionFactor = table.Column<double>(nullable: true),
                    ExtractionVolumeL = table.Column<double>(nullable: true),
                    WetWeightG = table.Column<double>(nullable: true),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    ZippedFile = table.Column<byte[]>(nullable: true),
                    SampleId = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawDataFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawDataFile_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawDataFile_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportFile",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    FileName = table.Column<string>(maxLength: 150, nullable: false),
                    SampleId = table.Column<int>(nullable: false),
                    FileContents = table.Column<byte[]>(nullable: true),
                    Downloaded = table.Column<bool>(nullable: false),
                    FileContentType = table.Column<int>(nullable: false),
                    FiledOn = table.Column<DateTime>(nullable: false),
                    DownloadedOn = table.Column<DateTime>(nullable: true),
                    DestinationFolder = table.Column<string>(maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFile_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnalyteSpec",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    ItemCategoryId = table.Column<int>(nullable: true),
                    ItemTypeId = table.Column<int>(nullable: true),
                    UpperLimit = table.Column<double>(nullable: true),
                    PanelTypeId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyteSpec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_PanelType_PanelTypeId",
                        column: x => x.PanelTypeId,
                        principalTable: "PanelType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnalyteStateFileFormat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    ItemCategoryId = table.Column<int>(nullable: true),
                    ItemTypeId = table.Column<int>(nullable: true),
                    ReportFileFormat = table.Column<string>(maxLength: 250, nullable: true),
                    ReportPercent = table.Column<bool>(nullable: false),
                    PanelTypeId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyteStateFileFormat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyteStateFileFormat_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteStateFileFormat_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteStateFileFormat_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteStateFileFormat_PanelType_PanelTypeId",
                        column: x => x.PanelTypeId,
                        principalTable: "PanelType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstrumentTypeAnalyte",
                columns: table => new
                {
                    AnalyteId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    AnalyteAlias = table.Column<string>(maxLength: 150, nullable: false),
                    InstrumentLoq = table.Column<double>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentTypeAnalyte", x => new { x.InstrumentTypeId, x.AnalyteId });
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyte_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PanelAnalyte",
                columns: table => new
                {
                    PanelId = table.Column<int>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelAnalyte", x => new { x.PanelId, x.AnalyteId });
                    table.ForeignKey(
                        name: "FK_PanelAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PanelAnalyte_Panel_PanelId",
                        column: x => x.PanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PanelPanel",
                columns: table => new
                {
                    ParentPanelId = table.Column<int>(nullable: false),
                    ChildPanelId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelPanel", x => new { x.ParentPanelId, x.ChildPanelId });
                    table.ForeignKey(
                        name: "FK_PanelPanel_Panel_ChildPanelId",
                        column: x => x.ChildPanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PanelPanel_Panel_ParentPanelId",
                        column: x => x.ParentPanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SamplePanel",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    SampleId = table.Column<int>(nullable: false),
                    PanelId = table.Column<int>(nullable: false),
                    ParentPanelName = table.Column<string>(nullable: true),
                    InstrumentTypeId = table.Column<int>(nullable: true),
                    AcquiredOn = table.Column<DateTime>(nullable: true),
                    Notes = table.Column<string>(maxLength: 150, nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplePanel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SamplePanel_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanel_Panel_PanelId",
                        column: x => x.PanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanel_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RawDataFileError",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    ErrorText = table.Column<string>(nullable: true),
                    ErroredOn = table.Column<DateTime>(nullable: false),
                    RawDataFileId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawDataFileError", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawDataFileError_RawDataFile_RawDataFileId",
                        column: x => x.RawDataFileId,
                        principalTable: "RawDataFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RawResult",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    RawAnalyteName = table.Column<string>(nullable: true),
                    RawValue = table.Column<string>(nullable: true),
                    InstrumentLoq = table.Column<double>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    RawDataFileId = table.Column<int>(nullable: false),
                    ParsedOn = table.Column<DateTime>(nullable: false),
                    SampleId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    AcquiredOn = table.Column<DateTime>(nullable: false),
                    Processed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawResult_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawResult_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawResult_RawDataFile_RawDataFileId",
                        column: x => x.RawDataFileId,
                        principalTable: "RawDataFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawResult_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SamplePanelAnalyte",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    SamplePanelId = table.Column<int>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: true),
                    AverageResult = table.Column<double>(nullable: true),
                    AveragePc = table.Column<double>(nullable: true),
                    Loq = table.Column<double>(nullable: true),
                    LoqPc = table.Column<double>(nullable: true),
                    Stdev = table.Column<double>(nullable: true),
                    Rsd = table.Column<double>(nullable: true),
                    Limit = table.Column<double>(nullable: true),
                    Processed = table.Column<bool>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplePanelAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyte_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyte_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReplicateResult",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    InstrumentLoq = table.Column<double>(nullable: false),
                    MeasuredResult = table.Column<double>(nullable: false),
                    DilutedResult = table.Column<double>(nullable: true),
                    WeightedResult = table.Column<double>(nullable: true),
                    Concentration = table.Column<double>(nullable: true),
                    Detectable = table.Column<double>(nullable: true),
                    Loq = table.Column<double>(nullable: true),
                    SamplePanelAnalyteId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    RawResultId = table.Column<int>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    AnalyzedOn = table.Column<DateTime>(nullable: false),
                    AcquiredOn = table.Column<DateTime>(nullable: false),
                    Processed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplicateResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_RawResult_RawResultId",
                        column: x => x.RawResultId,
                        principalTable: "RawResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_SamplePanelAnalyte_SamplePanelAnalyteId",
                        column: x => x.SamplePanelAnalyteId,
                        principalTable: "SamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Analyte1Id",
                table: "Analyte",
                column: "Analyte1Id",
                unique: true,
                filter: "[Analyte1Id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Analyte2Id",
                table: "Analyte",
                column: "Analyte2Id",
                unique: true,
                filter: "[Analyte2Id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Name",
                table: "Analyte",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_PanelTypeId",
                table: "Analyte",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_ItemCategoryId",
                table: "AnalyteSpec",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_ItemTypeId",
                table: "AnalyteSpec",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_PanelTypeId",
                table: "AnalyteSpec",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_AnalyteId_ItemCategoryId_ItemTypeId",
                table: "AnalyteSpec",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_ItemCategoryId",
                table: "AnalyteStateFileFormat",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_ItemTypeId",
                table: "AnalyteStateFileFormat",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_PanelTypeId",
                table: "AnalyteStateFileFormat",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId",
                table: "AnalyteStateFileFormat",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId1",
                table: "AspNetRoleClaims",
                column: "RoleId1");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId1",
                table: "AspNetUserClaims",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId1",
                table: "AspNetUserLogins",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId1",
                table: "AspNetUserRoles",
                column: "RoleId1");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_UserId1",
                table: "AspNetUserRoles",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_LabId",
                table: "AspNetUsers",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserTokens_UserId1",
                table: "AspNetUserTokens",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Client_ClientTypeId",
                table: "Client",
                column: "ClientTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Client_LabId",
                table: "Client",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Client_StateId",
                table: "Client",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Name_ClientTypeId",
                table: "Client",
                columns: new[] { "Name", "ClientTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_ClientId",
                table: "ClientLicense",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_StateId",
                table: "ClientLicense",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_Name_ClientId",
                table: "ClientLicense",
                columns: new[] { "Name", "ClientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientType_Name",
                table: "ClientType",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Instrument_InstrumentTypeId",
                table: "Instrument",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Instrument_LabId",
                table: "Instrument",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Instrument_Name",
                table: "Instrument",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentType_LabId",
                table: "InstrumentType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentType_Name",
                table: "InstrumentType",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyte_AnalyteId",
                table: "InstrumentTypeAnalyte",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrand_ClientId",
                table: "ItemBrand",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrand_ItemCategoryId",
                table: "ItemBrand",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrand_Name_ClientId",
                table: "ItemBrand",
                columns: new[] { "Name", "ClientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategory_ItemTypeId",
                table: "ItemCategory",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategory_StateId",
                table: "ItemCategory",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategory_Name_StateId",
                table: "ItemCategory",
                columns: new[] { "Name", "StateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemType_StateId",
                table: "ItemType",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemType_Name_StateId",
                table: "ItemType",
                columns: new[] { "Name", "StateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lab_LabToken",
                table: "Lab",
                column: "LabToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lab_Name",
                table: "Lab",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lab_StateId",
                table: "Lab",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_LabLicense_LabId",
                table: "LabLicense",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_LabLicense_LicenseNumber",
                table: "LabLicense",
                column: "LicenseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabLicense_Name",
                table: "LabLicense",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabLicense_StateId",
                table: "LabLicense",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_ClientId",
                table: "Manifest",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_MetrcManifestId_ClientId",
                table: "Manifest",
                columns: new[] { "MetrcManifestId", "ClientId" },
                unique: true,
                filter: "[MetrcManifestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_Name",
                table: "Panel",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Panel_PanelTypeId",
                table: "Panel",
                column: "PanelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_SopId",
                table: "Panel",
                column: "SopId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyte_AnalyteId",
                table: "PanelAnalyte",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelPanel_ChildPanelId",
                table: "PanelPanel",
                column: "ChildPanelId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelType_LabId",
                table: "PanelType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelType_Name",
                table: "PanelType",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelType_SopId",
                table: "PanelType",
                column: "SopId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_InstrumentTypeId",
                table: "RawDataFile",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_SampleId",
                table: "RawDataFile",
                column: "SampleId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFileError_RawDataFileId",
                table: "RawDataFileError",
                column: "RawDataFileId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_AnalyteId",
                table: "RawResult",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_InstrumentTypeId",
                table: "RawResult",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_RawDataFileId",
                table: "RawResult",
                column: "RawDataFileId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_SampleId",
                table: "RawResult",
                column: "SampleId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_AnalyteId",
                table: "ReplicateResult",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_InstrumentTypeId",
                table: "ReplicateResult",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_RawResultId",
                table: "ReplicateResult",
                column: "RawResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_SamplePanelAnalyteId",
                table: "ReplicateResult",
                column: "SamplePanelAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFile_SampleId",
                table: "ReportFile",
                column: "SampleId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ItemBrandId",
                table: "Sample",
                column: "ItemBrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_MetrcBatchId",
                table: "Sample",
                column: "MetrcBatchId",
                unique: true,
                filter: "[MetrcBatchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_MetrcPackageId",
                table: "Sample",
                column: "MetrcPackageId",
                unique: true,
                filter: "[MetrcPackageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_StrainId",
                table: "Sample",
                column: "StrainId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ManifestId_SampleNumber",
                table: "Sample",
                columns: new[] { "ManifestId", "SampleNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_InstrumentTypeId",
                table: "SamplePanel",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_PanelId",
                table: "SamplePanel",
                column: "PanelId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_SampleId_PanelId",
                table: "SamplePanel",
                columns: new[] { "SampleId", "PanelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyte_AnalyteId",
                table: "SamplePanelAnalyte",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyte_InstrumentTypeId",
                table: "SamplePanelAnalyte",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyte_SamplePanelId_AnalyteId",
                table: "SamplePanelAnalyte",
                columns: new[] { "SamplePanelId", "AnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sop_LabId",
                table: "Sop",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Sop_Name",
                table: "Sop",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_State_Abbreviation",
                table: "State",
                column: "Abbreviation",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_State_Name",
                table: "State",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Strain_ClientId",
                table: "Strain",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Strain_Name_ClientId",
                table: "Strain",
                columns: new[] { "Name", "ClientId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyteSpec");

            migrationBuilder.DropTable(
                name: "AnalyteStateFileFormat");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ClientLicense");

            migrationBuilder.DropTable(
                name: "EraseMe");

            migrationBuilder.DropTable(
                name: "FieldAuditLog");

            migrationBuilder.DropTable(
                name: "Instrument");

            migrationBuilder.DropTable(
                name: "InstrumentTypeAnalyte");

            migrationBuilder.DropTable(
                name: "LabLicense");

            migrationBuilder.DropTable(
                name: "PanelAnalyte");

            migrationBuilder.DropTable(
                name: "PanelPanel");

            migrationBuilder.DropTable(
                name: "RawDataFileError");

            migrationBuilder.DropTable(
                name: "ReplicateResult");

            migrationBuilder.DropTable(
                name: "ReportFile");

            migrationBuilder.DropTable(
                name: "SystemLog");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "RawResult");

            migrationBuilder.DropTable(
                name: "SamplePanelAnalyte");

            migrationBuilder.DropTable(
                name: "RawDataFile");

            migrationBuilder.DropTable(
                name: "Analyte");

            migrationBuilder.DropTable(
                name: "SamplePanel");

            migrationBuilder.DropTable(
                name: "InstrumentType");

            migrationBuilder.DropTable(
                name: "Panel");

            migrationBuilder.DropTable(
                name: "Sample");

            migrationBuilder.DropTable(
                name: "PanelType");

            migrationBuilder.DropTable(
                name: "ItemBrand");

            migrationBuilder.DropTable(
                name: "Manifest");

            migrationBuilder.DropTable(
                name: "Strain");

            migrationBuilder.DropTable(
                name: "Sop");

            migrationBuilder.DropTable(
                name: "ItemCategory");

            migrationBuilder.DropTable(
                name: "Client");

            migrationBuilder.DropTable(
                name: "ItemType");

            migrationBuilder.DropTable(
                name: "ClientType");

            migrationBuilder.DropTable(
                name: "Lab");

            migrationBuilder.DropTable(
                name: "State");
        }
    }
}
