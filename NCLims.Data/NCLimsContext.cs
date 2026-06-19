using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Models.Lims6000.LabAssets;
using NCLims.Models.Views;
using Z.EntityFramework.Plus;
using FileStorage = NCLims.Models.FileStorage;
using InstrumentTypeAnalyteLoq = NCLims.Models.InstrumentTypeAnalyteLoq;
using TestCategory = NCLims.Models.TestCategory;

namespace NCLims.Data;

public class NCLimsContext : IdentityDbContext<
    ApplicationUser, 
    ApplicationRole, 
    int,
    ApplicationUserClaim,
    ApplicationUserRole,
    ApplicationUserLogin,
    ApplicationRoleClaim,
    ApplicationUserToken>
{
    private readonly IUserResolverService? _userService;

    public DbSet<Analyte> Analytes { get; set; }
    public DbSet<AnalyteLimit> AnalyteLimits { get; set; }
    public DbSet<AnalyteCoAFormat> AnalyteCoAFormats { get; set; }
    public DbSet<AnalyteStateFileFormat> AnalyteStateFileFormats { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<ClientLicenseType> ClientLicenseTypes { get; set; }
    public DbSet<ClientLicenseCategory> ClientLicenseCategories { get; set; }
    public DbSet<ClientStateLicense> ClientStateLicenses { get; set; }
    public DbSet<ControlSampleSpecification> ControlSampleSampleSpecifications { get; set; }
    public DbSet<ControlSampleAnalyteSopSpecification> ControlSampleSampleAnalyteSopSpecifications { get; set; }
    public DbSet<PrepBatchControlSampleAnalyteSopSpecification> PrepBatchControlAnalyteSopSpecifications { get; set; }
    public DbSet<AnalyticalBatchControlAnalyteSopSpecification> AnalyticalBatchControlAnalyteSopSpecifications { get; set; }

    public DbSet<EraseMe> EraseMes { get; set; }
    public DbSet<FieldAuditLog> FieldAuditLogs { get; set; }
    public DbSet<FileStorage> FileStorage { get; set; }
    public DbSet<Image> Images { get; set; }
    public DbSet<Instrument> Instruments { get; set; }
    public DbSet<InstrumentCalibration> InstrumentCalibrations { get; set; }
    public DbSet<InstrumentConfigurationFile> InstrumentConfigurationFiles { get; set; }
    public DbSet<InstrumentType> InstrumentTypes { get; set; }
    public DbSet<InstrumentPeripheral> InstrumentPeripherals { get; set; }
    public DbSet<InstrumentTypeAnalyte> InstrumentTypeAnalytes { get; set; }
    public DbSet<InstrumentTypeAnalyteLoq> InstrumentTypeAnalyteLoqs { get; set; }
    public DbSet<Lab> Labs { get; set; }
    public DbSet<LabBatch> LabBatches { get; set; }
    public DbSet<LabBatchSamplePanel> LabBatchSamplePanels { get; set; }
    public DbSet<LabBatchSampleView> LabBatchSampleView { get; set; }
    public DbSet<LabBatchSampleView2> LabBatchSampleView2 { get; set; }
    public DbSet<LabCounter> LabCounters { get; set; }
    public DbSet<LabLicense> LabLicenses { get; set; }
    public DbSet<Manifest> Manifests { get; set; }
    public DbSet<ItemCategory> ItemCategories { get; set; } 
    public DbSet<ItemType> ItemTypes { get; set; }
    public DbSet<PotencyCategory> PotencyCategories { get; set; }
     public DbSet<ReportFile> ReportFiles { get; set; }
    public DbSet<ReportHistory> ReportHistory { get; set; }
    public DbSet<Sample> Samples { get; set; }
    public DbSet<ManifestSampleType> ManifestSampleTypes { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<SystemLog> SystemLogs { get; set; }
    public DbSet<TestCategory> TestCategory { get; set; } 
    public DbSet<TransferMetrc> TransferMetrc { get; set; }
    public DbSet<TransferPackageMetrc> TransferPackagesMetrc { get; set; }
    public DbSet<TransferMetrcTransporterDetails> TransferMetrcTransporterDetails { get; set; }
    public DbSet<NeededBy> NeededBy { get; set; }
    public DbSet<PotencyTargetGroup> PotencyTargetGroups { get; set; }
    public DbSet<CcSampleCategory> CcSampleCategories { get; set; }
    public DbSet<CCSampleType> CCSampleTypes { get; set; }
    public DbSet<ReplicateRequest> ReplicateRequests { get; set; }

    #region NewBatchModels

    public DbSet<LabAssetType> LabAssetTypes { get; set; }
    public DbSet<LabAsset> LabAssets { get; set; }
    public DbSet<DurableLabAsset> DurableLabAssets { get; set; }
    public DbSet<ReagentLabAsset> ReagentLabAssets { get; set; }
    public DbSet<PreparedReagentLabAsset> PreparedReagentLabAssets { get; set; }
    public DbSet<PurchasedReagentLabAsset> PurchasedReagentLabAssets { get; set; }
    public DbSet<ReferenceStandardCompound> ReferenceStandardCompounds { get; set; }
    public DbSet<ReferenceStandardConcentration> ReferenceStandardConcentrations { get; set; }
    public DbSet<LabDocument> LabDocuments { get; set; }
    public DbSet<MiscLabDocument> MiscLabDocuments { get; set; }
    public DbSet<InstrumentLabDocument> InstrumentLabDocuments { get; set; }
    public DbSet<InstrumentTypeLabDocument> InstrumentTypeLabDocuments { get; set; }
    public DbSet<SopLabDocument> SopLabDocuments { get; set; }
    public DbSet<LabAssetTypeLabDocument> LabAssetTypeLabDocuments{ get; set; }
    public DbSet<LabAssetLabDocument> LabAssetLabDocuments { get; set; }
    public DbSet<LabDocumentVersion> LabDocumentVersions { get; set; }
  
    public DbSet<BatchSop> BatchSops { get; set; }
    public DbSet<PrepBatchSop> PrepBatchSops { get; set; }
    public DbSet<AnalyticalBatchSop> AnalyticalBatchSops { get; set; }
    public DbSet<ReagentPrepLogBatchSop> ReagentPrepLogBatchSops { get; set; }

    public DbSet<ManifestSampleTypePrepBatchSop> ManifestSampleTypesPrepBatchSops { get; set; }
    public DbSet<PrepBatchSopAnalyticalBatchSop> PrepBatchSopAnalyticalBatchSops { get; set; }

    public DbSet<PrepBatchSopControlSample> PrepBatchSopControlSamples { get; set; }
    public DbSet<AnalyticalBatchSopControlSample> AnalyticalBatchSopControlSamples { get; set; }
    public DbSet<AnalyticalBatchSopAnalyte> AnalyticalBatchSopAnalytes { get; set; }
    public DbSet<ComputedAnalyteConstituent> ComputedAnalyteConstituents { get; set; }
    public DbSet<AnalyticalBatchSample> AnalyticalBatchSamples { get; set; }
    public DbSet<AnalyticalBatchPrepSample> AnalyticalBatchPrepSamples { get; set; }
    public DbSet<AnalyticalBatchPrepManifestSample> AnalyticalBatchPrepManifestSamples { get; set; }
    public DbSet<AnalyticalBatchPrepControlSample> AnalyticalBatchPrepControlSamples { get; set; }
    public DbSet<AnalyticalBatchPrepDupControlSample> AnalyticalBatchPrepDupControlSamples { get; set; }
    public DbSet<AnalyticalBatchControlSample> AnalyticalBatchControlSamples { get; set; }
    public DbSet<AnalyticalBatchSampleAnalyteResult> AnalyticalBatchSampleAnalyteResults { get; set; }
    public DbSet<SampleAnalyteReportableResult> SampleAnalyteReportableResults { get; set; }
    public DbSet<SopEnumType> SopEnumTypes { get; set; }
    public DbSet<SopEnumItem> SopEnumItems { get; set; }
    public DbSet<SopEnumTypeSopEnumItem> SopEnumTypeSopEnumItems { get; set; }
    public DbSet<SopField> SopFields { get; set; }
    public DbSet<LabAssetSopField> LabAssetSopFields { get; set; }
    public DbSet<SopProcedure> SopProcedures { get; set; }
    public DbSet<SopProcedureItem> SopProcedureItems { get; set; }
    public DbSet<SopAnalysisReviewComponent> SopAnalysisReviewComponents { get; set; }
    public DbSet<Batch> Batches { get; set; }
    public DbSet<PrepBatch> PrepBatches { get; set; }
    public DbSet<AnalyticalBatch> AnalyticalBatches { get; set; }
    public DbSet<ReagentPrepLogBatch> ReagentPrepLogBatches { get; set; }
    public DbSet<BatchObject> BatchObjects { get; set; }
    public DbSet<PrepBatchSample> PrepBatchSamples { get; set; }
    public DbSet<PrepBatchManifestSample> PrepBatchManifestSamples { get; set; }
    public DbSet<PrepBatchControlSample> PrepBatchControlSamples { get; set; }
    public DbSet<PrepBatchDupControlSample> PrepBatchDupControlSamples { get; set; }
    public DbSet<Assay> Assays { get; set; }
    public DbSet<AssayBundle> AssayBundles { get; set; }
    public DbSet<SampleAssay> SampleAssays { get; set; }
    public DbSet<AssayRequest> AssayRequests { get; set; }
    //public DbSet<Reason> Reasons { get; set; }
    public DbSet<InstrumentFile> InstrumentFiles { get; set; }
    public DbSet<InstrumentSample> InstrumentSamples { get; set; }
    public DbSet<InstrumentSampleAnalyte> InstrumentSampleAnalytes { get; set; }

    public DbSet<FileParser> FileParsers { get; set; }
    public DbSet<FileParserField> FileParsersField { get; set; }

    public DbSet<NavMenuItem> NavMenuItem { get; set; }

    public DbSet<EffectiveManifestSampleTypePrepBatchSopView> EffectiveManifestSampleTypePrepBatchSops { get; set; }
    public DbSet<EffectivePrepBatchSopAnalyticalBatchSopView> EffectivePrepBatchSopAnalyticalBatchSops { get; set; }
    public DbSet<UserDoC> UserDoCs { get; set; }
    public DbSet<DoCType> DoCTypes { get; set; }
  //  public DbSet<Pricing> Pricings { get; set; }
    public DbSet<ClientPricing> ClientPricings { get; set; }
    public DbSet<ClientUser> ClientUsers { get; set; }
    public DbSet<ClientRole> ClientRoles { get; set; }
    public DbSet<ClientUserRole> ClientUserRoles { get; set; }
    public DbSet<UserLab> UserLabs { get; set; }
    public DbSet<UserLabRole> UserLabRoles { get; set; }
    public DbSet<UserLabPermission> UserLabPermissions { get; set; }

    public DbSet<DBEnum> DBEnums { get; set; }
    public DbSet<LabAssetVendor> LabAssetVendors { get; set; }
    public DbSet<DefaultManifestSampleType> DefaultManifestSampleTypes { get; set; }

    #endregion


    
    public NCLimsContext(DbContextOptions<NCLimsContext> options, IUserResolverService? userService = null)
        : base(options)
    {
        _userService = userService;
        //QueryFilterManager.Filter<BaseModel>(q => q.Where(x => !x.Deleted));
        //QueryFilterManager.InitilizeGlobalFilter(this);
        FieldAuditPreAction();
    }

    public NCLimsContext(DbContextOptions<NCLimsContext> options)
        : base(options)
    {
        FieldAuditPreAction();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Assign _connectionString to the optionsBuilder:
        //if (_connectionString != null)
        //    optionsBuilder.UseSqlServer(_connectionString);    // Change to UseSqlite if you're using SQLite

        // Recommended: uncomment the following line to enable lazy-loading navigation hyperlinks in LINQPad:
        // if (InsideLINQPad) optionsBuilder.UseLazyLoadingProxies ();
        // (You'll need to add a reference to the Microsoft.EntityFrameworkCore.Proxies NuGet package, and
        //  mark your navigation properties as virtual.)

        // Recommended: uncomment the following line to enable the SQL trace window:
         if (InsideLINQPad) optionsBuilder.EnableSensitiveDataLogging (true);
    }

    // This property indicates whether or not you're running inside LINQPad:
    internal bool InsideLINQPad => AppDomain.CurrentDomain.FriendlyName.StartsWith("LINQPad");

    public override int SaveChanges()
    {
        ChangeTracking();
        var rowsAffected = 0;
        var saved = false;
        Audit audit = null;
        while (!saved)
        {
            try
            {
                audit = new Audit();
                audit.PreSaveChanges(this);
                rowsAffected = base.SaveChanges();
                saved = true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                foreach (var entry in ex.Entries)
                {
                    var databaseValues = entry.GetDatabaseValues();
                    entry.OriginalValues.SetValues(databaseValues);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        audit.PostSaveChanges();
        if (audit.Configuration.AutoSavePreAction == null) return rowsAffected;
        audit.Configuration.AutoSavePreAction(this, audit);
        base.SaveChanges();

        return rowsAffected;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        ChangeTracking();
        var rowsAffected = 0;
        var saved = false;
        Audit audit = null;
        while (!saved)
        {
            try
            {
                audit = new Audit();
                audit.PreSaveChanges(this);
                rowsAffected = await base.SaveChangesAsync(cancellationToken);
                saved = true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                foreach (var entry in ex.Entries)
                {
                    var databaseValues = entry.GetDatabaseValues();
                    entry.OriginalValues.SetValues(databaseValues);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        audit.PostSaveChanges();
        if (audit.Configuration.AutoSavePreAction == null) return rowsAffected;
        audit.Configuration.AutoSavePreAction(this, audit);
        rowsAffected  = await base.SaveChangesAsync(cancellationToken);

        return rowsAffected;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //  This makes all tables names singular instead of plural.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            entityType.SetTableName(entityType.DisplayName());
            //if (typeof(BaseModel).IsAssignableFrom(entityType.ClrType))
            //{
            //    entityType.AddSoftDeleteQueryFilter();
            //}
            //TODO: Line 186-189 to be uncommented at some stage
        }

        modelBuilder.ApplyConfiguration(new AnalyteConfig());
        modelBuilder.ApplyConfiguration(new AnalyteCoASpecConfig());
        modelBuilder.ApplyConfiguration(new AnalyteLimitConfig());
        modelBuilder.ApplyConfiguration(new AnalyteStateFileFormatConfig()); 
        modelBuilder.ApplyConfiguration(new ClientConfig());
        modelBuilder.ApplyConfiguration(new ClientLicenseConfig());
        modelBuilder.ApplyConfiguration(new ClientLicenseTypeConfig());
        modelBuilder.ApplyConfiguration(new ClientLicenseCategoryConfig());
        modelBuilder.ApplyConfiguration(new ClientTypeConfig());
        modelBuilder.ApplyConfiguration(new EraseMeConfig());
        modelBuilder.ApplyConfiguration(new FieldAuditLogConfig());
        modelBuilder.ApplyConfiguration(new FileStorageConfig());
        modelBuilder.ApplyConfiguration(new ImageConfig());
        modelBuilder.ApplyConfiguration(new InstrumentConfig());
        modelBuilder.ApplyConfiguration(new InstrumentPeripheralConfig());
        modelBuilder.ApplyConfiguration(new InstrumentTypeConfig());
        modelBuilder.ApplyConfiguration(new InstrumentTypeAnalyteConfig());
        modelBuilder.ApplyConfiguration(new InstrumentTypeAnalyteLoqConfig());
        modelBuilder.ApplyConfiguration(new LabBatchConfig());
        modelBuilder.ApplyConfiguration(new LabBatchSamplePanelConfig());
        modelBuilder.ApplyConfiguration(new LabBatchSampleViewConfig());
        modelBuilder.ApplyConfiguration(new LabBatchSampleView2Config());
        modelBuilder.ApplyConfiguration(new LabConfig());
        modelBuilder.ApplyConfiguration(new LabCounterConfig());
        modelBuilder.ApplyConfiguration(new LabLicenseConfig());
        modelBuilder.ApplyConfiguration(new ManifestConfig());
        modelBuilder.ApplyConfiguration(new ManifestSampleTypeConfig());
        modelBuilder.ApplyConfiguration(new PotencyCategoryConfig());
        modelBuilder.ApplyConfiguration(new ItemCategoryConfig());
        modelBuilder.ApplyConfiguration(new ItemTypeConfig());
        modelBuilder.ApplyConfiguration(new ReportFileConfig());
        modelBuilder.ApplyConfiguration(new ReportHistoryConfig());
        modelBuilder.ApplyConfiguration(new SampleConfig());
        modelBuilder.ApplyConfiguration(new SopProcedureConfig());
        modelBuilder.ApplyConfiguration(new SopProcedureItemConfig());
        modelBuilder.ApplyConfiguration(new SopAnalysisReviewComponentConfig());
        modelBuilder.ApplyConfiguration(new StateConfig());
        modelBuilder.ApplyConfiguration(new TestCategoryConfig());
        modelBuilder.ApplyConfiguration(new FileStorageConfig());
        modelBuilder.ApplyConfiguration(new TransferMetrcConfig());
        modelBuilder.ApplyConfiguration(new TransferPackageMetrcConfig());
        modelBuilder.ApplyConfiguration(new TransferPackageLabTestBatchMetrcConfig());
        modelBuilder.ApplyConfiguration(new NeededByConfig());
        modelBuilder.ApplyConfiguration(new PotencyTargetGroupConfig());
        modelBuilder.ApplyConfiguration(new CcSampleCategoryConfig());
        modelBuilder.ApplyConfiguration(new CcSampleTypeConfig());
        modelBuilder.ApplyConfiguration(new ReplicateRequestConfig());
        modelBuilder.ApplyConfiguration(new TransferMetrcTransporterDetailsConfig());

        NewBatchModelBuilder.NewBatchEntityMaps(modelBuilder);

        var cascadeFKs = modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetForeignKeys())
            .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

        foreach (var fk in cascadeFKs)
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        base.OnModelCreating(modelBuilder);
    }


    private void ChangeTracking()
    {
        // hey  
        var entries = ChangeTracker.Entries().ToList();

        foreach (var entry in entries.Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
        {
            // ReSharper disable once InvertIf
            var aa = entry.Properties.Where(p => p.Metadata.Name == "ModifiedOn").ToList();
            if (entry.Properties.Any(p => p.Metadata.Name == "ModifiedOn"))
            {
                var utcNow = DateTime.UtcNow;
                if (entry.State == EntityState.Added)
                    entry.Property("CreatedOn").CurrentValue = utcNow;
                entry.Property("ModifiedOn").CurrentValue = utcNow;
            }
        }

        foreach (var entry in entries.Where(e => e.State == EntityState.Deleted))
        {
            // ReSharper disable once InvertIf
            if (entry.Properties.Any(p => p.Metadata.Name == "IsDeleted"))
            {
                entry.Property("IsDeleted").CurrentValue = true;
                entry.State = EntityState.Modified;
                //entry.Property("Deleted").CurrentValue = true;
                //entry.Property("ModifiedOn").CurrentValue = DateTime.UtcNow;
                //entry.State = EntityState.Unchanged;
                //TODO: Line 248-250 to be uncommented and 246-247 to be deleted when soft delete filter is implimented
            }
        }
    }

    /// <summary>
    /// Sets up the field auditor for grabbing field changes to audit just before saving.
    /// </summary>
    private void FieldAuditPreAction()
    {
        AuditManager.DefaultConfiguration.AutoSavePreAction = (context, audit) =>
        {
            var fieldAuditEntries = audit.Entries.Select(auditEntry => 
                    new FieldAuditLog
                    {
                        TableName = auditEntry.EntitySetName,
                        EntityName = auditEntry.EntityTypeName,
                        Action = auditEntry.StateName,
                        User = _userService?.GetUserName(),
                        ActionOn = auditEntry.CreatedDate,
                        KeyValues = string.Join(";", auditEntry.Properties.Where(IsKeyPropertyFunc())
                            .Select(x => x.PropertyName + ":" + x.NewValueFormatted)),
                        OldValues = string.Join(";", auditEntry.Properties.Where(IsAuditablePropertyFunc())
                            .Select(x => x.PropertyName + ":" + x.OldValueFormatted)),
                        NewValues = string.Join(";", auditEntry.Properties.Where(IsAuditablePropertyFunc())
                            .Select(x => x.PropertyName + ":" + x.NewValueFormatted))
                    })
                .ToList();

            ((NCLimsContext) context).FieldAuditLogs.AddRange(fieldAuditEntries);

            // We don't want values from keys and infrastructure fields.
            static Func<AuditEntryProperty, bool> IsAuditablePropertyFunc()
            {
                return x =>
                    !x.PropertyName.EndsWith("ID") &&
                    !x.PropertyName.EndsWith("Id") &&
                    !x.PropertyName.Equals("CreatedOn") &&
                    !x.PropertyName.Equals("ModifiedOn") &&
                    !x.PropertyName.Equals("Rowversion");
            }

            // We only want fields that end with ID.
            static Func<AuditEntryProperty, bool> IsKeyPropertyFunc()
            {
                return x =>
                    x.PropertyName.EndsWith("ID") ||
                    x.PropertyName.EndsWith("Id");
            }
        };
    }
}