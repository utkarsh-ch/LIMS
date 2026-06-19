using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NCLims.Models;
using NCLims.Models.Views;
using System;

namespace NCLims.Data;

public class AnalyteConfig : BaseEntityTypeConfiguration<Analyte>
{
    public override void Configure(EntityTypeBuilder<Analyte> builder)
    {
        builder.HasIndex(p => new { p.Name }).IsUnique();
        builder.HasIndex(p => new { p.Cas }).IsUnique();
        base.Configure(builder);
    }
}

public class AnalyteCoASpecConfig : BaseEntityTypeConfiguration<AnalyteCoAFormat>
{
    public override void Configure(EntityTypeBuilder<AnalyteCoAFormat> builder)
    {
        builder.HasIndex(p => new
        {
            p.LabId,
            p.AnalyteId,
            p.ItemTypeId,
            p.ItemCategoryId,
            p.ClientLicenseTypeId,
            p.ClientLicenseCategoryId,
            p.TestCategoryId,
            p.PotencyCategoryId,
            p.Inhaled,
            p.Solvent
        }).HasFilter(null);
        base.Configure(builder);
    }
}

public class AnalyteLimitConfig : BaseEntityTypeConfiguration<AnalyteLimit>
{
    public override void Configure(EntityTypeBuilder<AnalyteLimit> builder)
    {
        builder.HasIndex(p => new
        {
            p.StateId,
            p.AnalyteId,
            p.ItemTypeId,
            p.ItemCategoryId,
            p.ClientLicenseTypeId,
            p.ClientLicenseCategoryId,
            p.TestCategoryId,
            p.PotencyCategoryId,
            p.Inhaled,
            p.Solvent
        }).IsUnique().HasFilter(null);
        base.Configure(builder);
    }
}

public class AnalyteStateFileFormatConfig : BaseEntityTypeConfiguration<AnalyteStateFileFormat>
{
    public override void Configure(EntityTypeBuilder<AnalyteStateFileFormat> builder)
    {
        builder.HasIndex(p => new
        {
            p.StateId,
            p.AnalyteId,
            p.ItemTypeId,
            p.ItemCategoryId,
            p.ClientLicenseTypeId,
            p.ClientLicenseCategoryId,
            p.TestCategoryId,
            p.PotencyCategoryId,
            p.Inhaled,
            p.Solvent,
            p.Retest
        }).IsUnique().HasFilter(null);
        base.Configure(builder);
    }
}

public class ClientConfig : BaseEntityTypeConfiguration<Client>
{
    public override void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasIndex(p => p.LimsClientApiID).IsUnique();
        builder.HasIndex(p => p.LimsClientApiKey).IsUnique();
        base.Configure(builder);
    }
}

//public class EffectiveDateBaseModelConfig : BaseEntityTypeConfiguration<EffectiveDataBaseModel>
//{
//    public override void Configure(EntityTypeBuilder<EffectiveDataBaseModel> builder)
//    {
//        builder.Property(p => p.EffectiveUntil)
//            .HasDefaultValueSql(DateTime.MaxValue.ToString(CultureInfo.InvariantCulture))
//            .ValueGeneratedOnAdd();
//        base.Configure(builder);
//    }

//}
public class ClientLicenseConfig : BaseEntityTypeConfiguration<ClientStateLicense>
{
    public override void Configure(EntityTypeBuilder<ClientStateLicense> builder)
    {
        builder.HasIndex(p => p.LicenseNumber).IsUnique()
            .HasAnnotation("Relational:Filter", "Deleted = 0");
        base.Configure(builder);
    }
}

public class ClientLicenseCategoryConfig : BaseEntityTypeConfiguration<ClientLicenseCategory>
{
    public override void Configure(EntityTypeBuilder<ClientLicenseCategory> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique().HasFilter(null);
        base.Configure(builder);
    }
}

public class ClientLicenseTypeConfig : BaseEntityTypeConfiguration<ClientLicenseType>
{
    public override void Configure(EntityTypeBuilder<ClientLicenseType> builder)
    {
        builder.HasIndex(p => new { p.StateId, p.Name }).IsUnique().HasFilter(null);
        base.Configure(builder);
    }
}

public class ClientTypeConfig : BaseEntityTypeConfiguration<ClientType>
{
    public override void Configure(EntityTypeBuilder<ClientType> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique();
        base.Configure(builder);
    }
}

public class EraseMeConfig : BaseEntityTypeConfiguration<EraseMe>
{
}

public class FieldAuditLogConfig : BaseEntityTypeConfiguration<FieldAuditLog>
{
}

public class FileStorageConfig : BaseEntityTypeConfiguration<FileStorage>
{
    public override void Configure(EntityTypeBuilder<FileStorage> builder)
    {
        builder
            .HasOne(otp => otp.Sample)
            .WithOne(o => o.FileStorage)
            .HasForeignKey<FileStorage>(b => b.SampleId);
        builder
            .HasOne(otp => otp.Client)
            .WithOne(p => p.FileStorage)
            .HasForeignKey<FileStorage>(b => b.ClientId);
        builder
            .HasOne(otp => otp.ReportFile)
            .WithOne(p => p.FileStorage)
            .HasForeignKey<FileStorage>(b => b.ReportFileId);
        builder
            .HasOne(otp => otp.InstrumentFile)
            .WithOne(inf => inf.FileStorage)
            .HasForeignKey<FileStorage>(fs => fs.InstrumentFileId);
        builder
            .HasOne(otp => otp.LabDocumentVersion)
            .WithOne(inf => inf.FileStorage)
            .HasForeignKey<FileStorage>(fs => fs.LabDocumentVersionId);


        builder.HasIndex(p => p.NewFileName).IsUnique();

        base.Configure(builder);
    }
}

public class ImageConfig : BaseEntityTypeConfiguration<Image>
{
    public override void Configure(EntityTypeBuilder<Image> builder)
    {
        base.Configure(builder);
    }
}

public class InstrumentConfig : BaseEntityTypeConfiguration<Instrument>
{
    public override void Configure(EntityTypeBuilder<Instrument> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique();       
        base.Configure(builder);
    }
}
public class InstrumentPeripheralConfig : BaseEntityTypeConfiguration<InstrumentPeripheral>
{
    public override void Configure(EntityTypeBuilder<InstrumentPeripheral> builder)
    {
        builder
         .HasOne(ita => ita.Instrument)
         .WithMany(it => it.InstrumentPeripherals)
         .HasForeignKey(it => it.InstrumentId);
        builder
          .HasOne(ita => ita.DurableLabAsset)
          .WithOne(it => it.InstrumentPeripheral)
          .HasForeignKey<InstrumentPeripheral>(ita => ita.DurableLabAssetId);
        base.Configure(builder);
    }
}

public class InstrumentTypeConfig : BaseEntityTypeConfiguration<InstrumentType>
{
    public override void Configure(EntityTypeBuilder<InstrumentType> builder)
    {
        builder.HasIndex(p => new { p.Name, p.LabId }).IsUnique();
        base.Configure(builder);
    }
}

public class InstrumentTypeAnalyteConfig : IEntityTypeConfiguration<InstrumentTypeAnalyte>
{
    public  void Configure(EntityTypeBuilder<InstrumentTypeAnalyte> builder)
    {
        builder
            .HasKey(ita => new { ita.InstrumentTypeId, ita.AnalyteId, ita.AnalyteAlias });
        builder
            .HasOne(ita => ita.InstrumentType)
            .WithMany(it => it.InstrumentTypeAnalytes)
            .HasForeignKey(it => it.InstrumentTypeId);
        builder
            .HasOne(ita => ita.Analyte)
            .WithMany(an => an.InstrumentTypeAnalytes)
            .HasForeignKey(ita => ita.AnalyteId);
        builder
            .HasIndex(ita => new { ita.AnalyteAlias, ita.InstrumentTypeId })
            .HasFilter(null);
    }
}

public class InstrumentTypeAnalyteLoqConfig : BaseEntityTypeConfiguration<InstrumentTypeAnalyteLoq>
{
    public override void Configure(EntityTypeBuilder<InstrumentTypeAnalyteLoq> builder)
    {
        builder.HasIndex(p =>
            new
            {
                p.AnalyteId,
                p.InstrumentTypeId,
                p.ItemTypeId,
                p.ItemCategoryId,
                p.ClientLicenseTypeId,
                p.ClientLicenseCategoryId,
                p.TestCategoryId,
                p.PotencyCategoryId,
                p.Inhaled,
                p.Solvent
            }).IsUnique().HasFilter(null);

        base.Configure(builder);
    }
}

public class ItemCategoryConfig : BaseEntityTypeConfiguration<ItemCategory>
{
    public override void Configure(EntityTypeBuilder<ItemCategory> builder)
    {
        builder.HasIndex(p => new { p.Name, p.ItemTypeId }).IsUnique();
        base.Configure(builder);
    }
}

public class ItemTypeConfig : BaseEntityTypeConfiguration<ItemType>
{
    public override void Configure(EntityTypeBuilder<ItemType> builder)
    {
        builder.HasIndex(p => new { p.Name, p.StateId }).IsUnique();
        base.Configure(builder);
    }
}

public class LabConfig : BaseEntityTypeConfiguration<Lab>
{
    public override void Configure(EntityTypeBuilder<Lab> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique();
        builder.HasIndex(l => l.LabToken).IsUnique();
        
        // Navigation properties for lab-specific roles and permissions
        builder.HasMany(l => l.UserLabRoles)
            .WithOne(ulr => ulr.Lab)
            .HasForeignKey(ulr => ulr.LabId)
            .OnDelete(DeleteBehavior.NoAction);
            
        builder.HasMany(l => l.UserLabPermissions)
            .WithOne(ulp => ulp.Lab)
            .HasForeignKey(ulp => ulp.LabId)
            .OnDelete(DeleteBehavior.NoAction);
        
        base.Configure(builder);
    }
}

public class LabBatchConfig : BaseEntityTypeConfiguration<LabBatch>
{
    public override void Configure(EntityTypeBuilder<LabBatch> builder)
    {
        builder.HasIndex(lb => new { lb.LabId, lb.LabBatchNr }).IsUnique();
        base.Configure(builder);
    }
}

public class LabBatchSamplePanelConfig : BaseEntityTypeConfiguration<LabBatchSamplePanel>
{
    public override void Configure(EntityTypeBuilder<LabBatchSamplePanel> builder)
    {
        builder
            .HasIndex(lbsp => new { lbsp.LabBatchId, lbsp.SamplePanelId })
            .IsUnique()
            .HasAnnotation("Relational:Filter", "Deleted = 0");
        builder
            .HasIndex(lbsp => new { lbsp.BatchType, lbsp.SamplePanelId })
            .IsUnique()
            .HasAnnotation("Relational:Filter", "Deleted = 0");
        builder
            .HasIndex(lbsp => new { lbsp.BatchType, lbsp.Deleted })
            .IncludeProperties(lbsp => new { lbsp.Active, lbsp.LabBatchId, lbsp.SamplePanelId, lbsp.Status });

        base.Configure(builder);

    }
}

public class LabBatchSampleViewConfig : IEntityTypeConfiguration<LabBatchSampleView>
{
    public void Configure(EntityTypeBuilder<LabBatchSampleView> builder)
    {
        builder.ToView("LabBatchSampleView").HasNoKey();
    }
}

public class LabBatchSampleView2Config : IEntityTypeConfiguration<LabBatchSampleView2>
{
    public void Configure(EntityTypeBuilder<LabBatchSampleView2> builder)
    {
        builder.ToView("LabBatchSampleView2").HasNoKey();
    }
}

public class LabCounterConfig : BaseEntityTypeConfiguration<LabCounter>
{
    public override void Configure(EntityTypeBuilder<LabCounter> builder)
    {
        builder.HasIndex(lc => new { lc.LabId, lc.CounterName })
            .IsUnique();
        base.Configure(builder);

    }
}

public class LabLicenseConfig : BaseEntityTypeConfiguration<LabLicense>
{
    public override void Configure(EntityTypeBuilder<LabLicense> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique();
        builder.HasIndex(p => p.LicenseNumber).IsUnique();
        builder
           .HasOne(p => p.ClientLicenseCategory)
           .WithMany(p => p.LabLicenses)
           .HasForeignKey(p => p.ClientLicenseCategoryId);
        base.Configure(builder);
    }
}

public class ManifestConfig : BaseEntityTypeConfiguration<Manifest>
{
    public override void Configure(EntityTypeBuilder<Manifest> builder)
    {
        builder.ToTable(tb => tb.HasTrigger("Trigger_InsertUpdateStateId"));
        builder.HasIndex(m => new { m.StateId, m.MetrcManifestId }).IsUnique();
        builder.HasIndex(m => new { m.LabId, m.LabManifestNr }).IsUnique();
        builder.HasIndex(m => m.ConfidentCannabisId)
            .IsUnique()
            .HasFilter("ConfidentCannabisId is not null");

        base.Configure(builder);
    }
}

public class PotencyCategoryConfig : BaseEntityTypeConfiguration<PotencyCategory>
{
    public override void Configure(EntityTypeBuilder<PotencyCategory> builder)
    {
        builder.HasIndex(oc => new { oc.Name, oc.StateId }).IsUnique().HasFilter(null);
        base.Configure(builder);
    }
}


public class ReportFileConfig : BaseEntityTypeConfiguration<ReportFile>
{
    public override void Configure(EntityTypeBuilder<ReportFile> builder)
    {
        builder
            .HasOne(m => m.Manifest)
            .WithMany(r => r.ReportFiles)
            .HasForeignKey(rh => rh.ManifestId);

        base.Configure(builder);
    }
}

public class ReportHistoryConfig : BaseEntityTypeConfiguration<ReportHistory>
{
    public override void Configure(EntityTypeBuilder<ReportHistory> builder)
    {
        
        builder
            .HasOne(rh => rh.ReportFile)
            .WithMany(sp => sp.ReportHistories)
            .HasForeignKey(rh => rh.ReportFileId);

        base.Configure(builder);
    }
}



public class SampleConfig : BaseEntityTypeConfiguration<Sample>
{
    public override void Configure(EntityTypeBuilder<Sample> builder)
    {
        builder.HasIndex(s => new { s.LabSampleNr, s.LabId }).IsUnique();
        builder.HasIndex(s => s.MetrcPackageNr).IsUnique();
        builder.HasIndex(s => s.ConfidentCannabisId)
            .IsUnique()
            .HasFilter("ConfidentCannabisId is not null");

        builder
            .HasIndex(s => s.LabId)
            .IncludeProperties(s => new { s.ItemCategoryId, s.LabSampleNr, s.ManifestId });

        builder.HasIndex(p => p.Active).HasFilter(null);

        builder
            .HasIndex(s => s.ManifestSampleTypeId)
            .IncludeProperties(s => s.LabSampleNr);

        builder.Property(p => p.Solvent).HasDefaultValue(false);
        builder.Property(p => p.Inhaled).HasDefaultValue(false);

        builder
            .HasOne(s => s.ManifestSampleType)
            .WithMany(o => o.Samples)
            .HasForeignKey(s => s.ManifestSampleTypeId);

        base.Configure(builder);
    }
}


public class ManifestSampleTypeConfig : BaseEntityTypeConfiguration<ManifestSampleType>
{
    public override void Configure(EntityTypeBuilder<ManifestSampleType> builder)
    {
        builder.HasIndex(p => new { p.Slug, p.LabId }).IsUnique();
        base.Configure(builder);
    }
}

public class StateConfig : BaseEntityTypeConfiguration<State>
{
    public override void Configure(EntityTypeBuilder<State> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique();
        builder.HasIndex(p => p.Abbreviation).IsUnique();
        base.Configure(builder);
    }
}

public class TestCategoryConfig : BaseEntityTypeConfiguration<TestCategory>
{
    public override void Configure(EntityTypeBuilder<TestCategory> builder)
    {
        builder.HasIndex(tc => new { tc.Name, tc.StateId }).IsUnique();
        base.Configure(builder);
    }
}

public class TransferMetrcConfig : IEntityTypeConfiguration<TransferMetrc>
{
    public void Configure(EntityTypeBuilder<TransferMetrc> builder)
    {
        builder.HasIndex(p => p.ManifestNumber).IsUnique();
        builder
           .HasOne(tp => tp.Manifest)
           .WithOne(t => t.TransferMetrc)
           .HasForeignKey<TransferMetrc>(b => b.ManifestId);
        builder
          .HasOne(tp => tp.Lab)
          .WithMany(t => t.Transfers)
          .HasForeignKey(b => b.LabId);
    }
}

public class TransferPackageMetrcConfig : IEntityTypeConfiguration<TransferPackageMetrc>
{
    public void Configure(EntityTypeBuilder<TransferPackageMetrc> builder)
    {
        builder
            .HasOne(tp => tp.Transfer)
            .WithMany(t => t.TransferPackages)
            .HasForeignKey(b => b.TransferMetrcId);
    }
}

public class TransferPackageLabTestBatchMetrcConfig : IEntityTypeConfiguration<TransferPackageLabTestBatchMetrc>
{
    public void Configure(EntityTypeBuilder<TransferPackageLabTestBatchMetrc> builder)
    {
        builder
            .HasOne(tp => tp.TransferPackage)
            .WithMany(t => t.RequiredLabTestBatches)
            .HasForeignKey(b => b.TransferPackageId);
    }
}

public class NeededByConfig : BaseEntityTypeConfiguration<NeededBy>
{
    public override void Configure(EntityTypeBuilder<NeededBy> builder)
    {
        builder
            .HasOne(tp => tp.Lab)
            .WithMany(t => t.NeededByList)
            .HasForeignKey(b => b.LabId);

        builder
            .HasOne(tp => tp.TestCategory)
            .WithMany(t => t.NeededByList)
            .HasForeignKey(b => b.TestCategoryId);

        var dowConverter = new ValueConverter<DayOfWeek, string>(
            v => v.ToString(),
            v => (DayOfWeek)Enum.Parse(typeof(DayOfWeek), v));


        builder.Property(e => e.NeededByDow)
            .HasConversion(dowConverter)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(e => e.ReceivedDow)
            .HasConversion(dowConverter)
            .HasMaxLength(10)
            .IsRequired();

        builder
            .HasIndex(nb => new { nb.LabId, nb.TestCategoryId, nb.MicroSelected, nb.ReceivedDow, nb.IsEarlyStart })
            .IsUnique()
            .HasFilter(null);

        base.Configure(builder);
    }
}

public class PotencyTargetGroupConfig : BaseEntityTypeConfiguration<PotencyTargetGroup>
{
    public override void Configure(EntityTypeBuilder<PotencyTargetGroup> builder)
    {
        builder.HasIndex(tc => new { tc.ItemCategoryId, tc.TargetGroup, tc.UnitsOfMeasure, tc.PotencyRule }).IsUnique();
        builder.HasOne(tc => tc.ItemCategories)
            .WithOne(t => t.PotencyTargetGroup)
            .HasForeignKey<PotencyTargetGroup>(b => b.ItemCategoryId);
        base.Configure(builder);
    }
}

public class CcSampleCategoryConfig : IEntityTypeConfiguration<CcSampleCategory>
{
    public void Configure(EntityTypeBuilder<CcSampleCategory> builder)
    {
        builder.HasIndex(sc => new { sc.Name }).IsUnique();
        builder.HasMany(tc => tc.SampleTypes)
            .WithOne(t => t.SampleCategory)
            .HasForeignKey(b => b.CcSampleCategoryId);
    }
}

public class CcSampleTypeConfig : IEntityTypeConfiguration<CCSampleType>
{
    public void Configure(EntityTypeBuilder<CCSampleType> builder)
    {
        builder.HasIndex(st => new { st.Name, st.CcSampleCategoryId }).IsUnique();
        builder.HasMany(tc => tc.ItemCategories)
            .WithOne(t => t.SampleType)
            .HasForeignKey(b => b.CcSampleTypeId);
    }
}
public class ReplicateRequestConfig : BaseEntityTypeConfiguration<ReplicateRequest>
{
    public override void Configure(EntityTypeBuilder<ReplicateRequest> builder)
    {
        builder.HasOne(r => r.User)
               .WithMany(u => u.ReplicateRequests)
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        
        base.Configure(builder);
    }
}
public class TransferMetrcTransporterDetailsConfig : BaseEntityTypeConfiguration<TransferMetrcTransporterDetails>
{
    public override void Configure(EntityTypeBuilder<TransferMetrcTransporterDetails> builder)
    {
        builder.HasKey(x => x.Id);

        builder
           .HasOne(x => x.TransferMetrc)
            .WithMany(x => x.TransporterDetails)
            .HasForeignKey(x => x.TransferMetrcId)
            .OnDelete(DeleteBehavior.Cascade);

        base.Configure(builder);
    }
}
    