using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NCLims.Models;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Data;

public class NewBatchModelBuilder
{
    public static void NewBatchEntityMaps(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BatchSop>()
            .HasDiscriminator<string>("disc")
            .HasValue<PrepBatchSop>("prep")
            .HasValue<AnalyticalBatchSop>("ana")
            .HasValue<ReagentPrepLogBatchSop>("stdprep");

        modelBuilder.Entity<PrepBatchSopControlSample>()
            .HasDiscriminator<string>("disc")
            .HasValue<PrepBatchSopControlSample>("ctl")
            .HasValue<PrepBatchSopDupControlSample>("dupctl");

        modelBuilder.Entity<SopField>()
            .HasDiscriminator<string>("disc")
            .HasValue<TextSopField>("text")
            .HasValue<DoubleSopField>("double")
            .HasValue<InstrumentTypeSopField>("instr")
            .HasValue<UserSopField>("role")
            .HasValue<DateTimeSopField>("date")
            .HasValue<SopEnumSopField>("sopenum")
            .HasValue<LabAssetSopField>("asset")
            .HasValue<ReagentLabAssetSopField>("reagent")
            .HasValue<TableColumnTextSopField>("coltext")
            .HasValue<TableColumnIntSopField>("colint")
            .HasValue<TableColumnDoubleSopField>("coldouble")
            .HasValue<TableColumnDateTimeField>("coldate");

        modelBuilder.Entity<Batch>()
            .HasDiscriminator<string>("disc")
            .HasValue<PrepBatch>("prep")
            .HasValue<AnalyticalBatch>("ana")
            .HasValue<ReagentPrepLogBatch>("stprep");

        modelBuilder.Entity<LabAsset>()
            .HasDiscriminator<string>("disc")
            .HasValue<DurableLabAsset>("dur")
            .HasValue<PurchasedReagentLabAsset>("pur")
            .HasValue<PreparedReagentLabAsset>("prep");

        modelBuilder.Entity<LabDocument>()
            .HasDiscriminator<string>("disc")
            .HasValue<MiscLabDocument>(MiscLabDocument.Discriminator)
            .HasValue<InstrumentLabDocument>(InstrumentLabDocument.Discriminator)
            .HasValue<InstrumentTypeLabDocument>(InstrumentTypeLabDocument.Discriminator)
            .HasValue<SopLabDocument>(SopLabDocument.Discriminator)
            .HasValue<LabAssetTypeLabDocument>(LabAssetTypeLabDocument.Discriminator)
            .HasValue<LabAssetLabDocument>(LabAssetLabDocument.Discriminator);

        modelBuilder.Entity<ControlSampleAnalyteSopSpecification>()
            .HasDiscriminator<string>("disc")
            .HasValue<PrepBatchControlSampleAnalyteSopSpecification>("prep")
            .HasValue<AnalyticalBatchControlAnalyteSopSpecification>("ana");

        modelBuilder.Entity<PrepBatch>()
            .Property(b => b.PrepBatchSopId)
            .HasColumnName("BatchSopId")
            .IsRequired();

        modelBuilder.Entity<AnalyticalBatch>()
            .Property(b => b.AnalyticalBatchSopId)
            .HasColumnName("BatchSopId")
            .IsRequired();

        modelBuilder.Entity<PrepBatchSample>()
            .HasDiscriminator<string>("disc")
            .HasValue<PrepBatchManifestSample>("man")
            .HasValue<PrepBatchControlSample>("ctl")
            .HasValue<PrepBatchDupControlSample>("dupctl");

        modelBuilder.Entity<AnalyticalBatchSample>()
            .HasDiscriminator<string>("disc")
            .HasValue<AnalyticalBatchPrepManifestSample>("prepman")
            .HasValue<AnalyticalBatchPrepControlSample>("prepctl")
            .HasValue<AnalyticalBatchPrepDupControlSample>("prepdup")
            // The SQL User Define Function called dbo.AnalyticalBatchSampleName
            // uses this string "ctl" in a query.  
            .HasValue<AnalyticalBatchControlSample>("ctl");

        modelBuilder.Entity<BatchObject>()
            .HasDiscriminator<string>("disc")
            .HasValue<InstrumentBatchObject>("instr")
            .HasValue<TextBatchObject>("text")
            .HasValue<DoubleBatchObject>("double")
            .HasValue<DateTimeBatchObject>("date")
            .HasValue<UserBatchObject>("user")
            .HasValue<SopEnumBatchObject>("sopenum")
            .HasValue<LabAssetBatchObject>("asset")
            .HasValue<LabAssetBatchObject.ReagentLabAssetBatchObject>("reagent");

        modelBuilder.Entity<FileParserField>()
            .HasDiscriminator<string>("disc")
            .HasValue<SingleValueParserField>("single")
            .HasValue<TableValueParserField>("table");

        modelBuilder.ApplyConfiguration(new BatchSopConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchSopConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchSopConfig());
        modelBuilder.ApplyConfiguration(new ReagentPrepLogBatchSopConfig());

        modelBuilder.ApplyConfiguration(new LabAssetConfig());
        modelBuilder.ApplyConfiguration(new DurableLabAssetConfig());
        modelBuilder.ApplyConfiguration(new ReagentLabAssetConfig());
        modelBuilder.ApplyConfiguration(new PreparedReagentLabAssetConfig());
        modelBuilder.ApplyConfiguration(new PurchasedReagentLabAssetConfig());
        modelBuilder.ApplyConfiguration(new LabAssetTypeConfig());
        modelBuilder.ApplyConfiguration(new ReferenceStandardCompoundConfig());
        modelBuilder.ApplyConfiguration(new ReferenceStandardConcentrationConfig());

        modelBuilder.ApplyConfiguration(new LabDocumentConfig());
        modelBuilder.ApplyConfiguration(new MiscLabDocumentConfig());
        modelBuilder.ApplyConfiguration(new InstrumentLabDocumentConfig());
        modelBuilder.ApplyConfiguration(new InstrumentTypeLabDocumentConfig());
        modelBuilder.ApplyConfiguration(new SopLabDocumentConfig());
        modelBuilder.ApplyConfiguration(new LabAssetTypeLabDocumentConfig());
        modelBuilder.ApplyConfiguration(new LabAssetLabDocumentConfig());
        modelBuilder.ApplyConfiguration(new LabDocumentConfig());
        modelBuilder.ApplyConfiguration(new LabDocumentVersionConfig());

        modelBuilder.ApplyConfiguration(new SopFieldConfig());
        modelBuilder.ApplyConfiguration(new TextSopFieldConfig());
        modelBuilder.ApplyConfiguration(new DateTimeSopFieldConfig());
        modelBuilder.ApplyConfiguration(new DoubleSopFieldConfig());
        modelBuilder.ApplyConfiguration(new InstrumentSopFieldConfig());
        modelBuilder.ApplyConfiguration(new RoleSopFieldConfig());
        modelBuilder.ApplyConfiguration(new SopEnumSopFieldFieldConfig());
        modelBuilder.ApplyConfiguration(new LabAssetSopFieldConfig());
        modelBuilder.ApplyConfiguration(new ReagentLabAssetSopFieldConfig());
        modelBuilder.ApplyConfiguration(new TableColumnTextSopFieldConfig());
        modelBuilder.ApplyConfiguration(new TableColumnIntSopFieldConfig());
        modelBuilder.ApplyConfiguration(new TableColumnDoubleSopFieldConfig());
        modelBuilder.ApplyConfiguration(new TableColumnDateTimeFieldConfig());

        modelBuilder.ApplyConfiguration(new PrepBatchSopControlSamplesConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchSopDupControlSamplesConfig());

        modelBuilder.ApplyConfiguration(new BatchConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchConfig());
        modelBuilder.ApplyConfiguration(new ReagentPrepLogBatchConfig());

        modelBuilder.ApplyConfiguration(new AnalyticalBatchSopAnalyteConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchSopControlSampleConfig());

        modelBuilder.ApplyConfiguration(new PrepBatchSampleConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchManifestSampleConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchControlSampleConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchDupControlSampleConfig());

        modelBuilder.ApplyConfiguration(new AnalyticalBatchSampleConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchPrepSampleConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchPrepManifestSampleConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchPrepControlSampleConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchPrepDupControlSampleConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchControlSampleConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchSampleAnalyteResultConfig());
        modelBuilder.ApplyConfiguration(new ComputedAnalyteConstituentConfig());

        modelBuilder.ApplyConfiguration(new BatchObjectConfig());
        modelBuilder.ApplyConfiguration(new InstrumentBatchObjectConfig());
        modelBuilder.ApplyConfiguration(new DateTimeBatchObjectConfig());
        modelBuilder.ApplyConfiguration(new UserBatchObjectConfig());
        modelBuilder.ApplyConfiguration(new SopEnumBatchObjectConfig());
        modelBuilder.ApplyConfiguration(new LabAssetBatchObjectConfig());
        modelBuilder.ApplyConfiguration(new ReagentLabAssetBatchObjectConfig());

        modelBuilder.ApplyConfiguration(new ManifestSampleTypePrepBatchSopConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchSopAnalyticalBatchSopConfig());

        modelBuilder.ApplyConfiguration(new AssayConfig());
        modelBuilder.ApplyConfiguration(new AssayBundleConfig());
        modelBuilder.ApplyConfiguration(new SampleAssayConfig());
        modelBuilder.ApplyConfiguration(new AssayRequestConfig());
        modelBuilder.ApplyConfiguration(new SampleAnalyteReportableResultConfig());
        //modelBuilder.ApplyConfiguration(new ReasonConfig());

        modelBuilder.ApplyConfiguration(new SopEnumTypeConfig());
        modelBuilder.ApplyConfiguration(new SopEnumItemConfig());
        modelBuilder.ApplyConfiguration(new SopEnumTypeSopEnumItemConfig());

        modelBuilder.ApplyConfiguration(new InstrumentFileConfig());
        modelBuilder.ApplyConfiguration(new InstrumentSampleConfig());
        modelBuilder.ApplyConfiguration(new InstrumentSampleAnalyteConfig());

        modelBuilder.ApplyConfiguration(new FileParserConfig());
        modelBuilder.ApplyConfiguration(new FileParserFieldConfig());

        modelBuilder.ApplyConfiguration(new NavMenuItemConfig());

        modelBuilder.ApplyConfiguration(new EffectiveManifestSampleTypePrepBatchSopViewConfig());
        modelBuilder.ApplyConfiguration(new EffectivePrepBatchSopAnalyticalBatchSopViewConfig());

        modelBuilder.ApplyConfiguration(new UserDoCConfig());
        modelBuilder.ApplyConfiguration(new DoCTypeConfig());

//        modelBuilder.ApplyConfiguration(new PricingConfig());
//        modelBuilder.ApplyConfiguration(new ClientPricingConfig());

        modelBuilder.ApplyConfiguration(new ControlSampleSpecificationConfig());

        modelBuilder.ApplyConfiguration(new ControlSampleAnalyteSopSpecificationConfig());
        modelBuilder.ApplyConfiguration(new PrepBatchControlSampleAnalyteSopSpecificationConfig());
        modelBuilder.ApplyConfiguration(new AnalyticalBatchControlAnalyteSopSpecificationConfig());

        modelBuilder.ApplyConfiguration(new SopAnalysisReviewComponentConfig());

        modelBuilder.ApplyConfiguration(new UserLabConfig());
        modelBuilder.ApplyConfiguration(new UserLabRoleConfig());
        modelBuilder.ApplyConfiguration(new UserLabPermissionConfig());
        modelBuilder.ApplyConfiguration(new ApplicationUserConfig());
        modelBuilder.ApplyConfiguration(new ApplicationRoleConfig());

        modelBuilder.ApplyConfiguration(new DBEnumConfig());
 
        modelBuilder.ApplyConfiguration(new LabAssetVendorConfig());
    }
}

public class BatchSopConfig : BaseEntityTypeConfiguration<BatchSop>
{
    public override void Configure(EntityTypeBuilder<BatchSop> builder)
    {
        var sopName = nameof(BatchSop.Sop);
        var versionName = nameof(BatchSop.Version);
        var labidName = nameof(BatchSop.LabId);
        builder.HasIndex(sopName, versionName, labidName, "disc")
            .IsUnique()
            .HasFilter(null);

        builder.Property(p => p.Version)
            .HasDefaultValue("1.0.0")
            .ValueGeneratedOnAdd();

        var typeConverter = new ValueConverter<DecimalFormatType, string>(
            v => v.ToString(),
            v => (DecimalFormatType)Enum.Parse(typeof(DecimalFormatType), v));

        builder.Property(p => p.DecimalFormatType)
            .HasConversion(typeConverter)
            .HasDefaultValue(DecimalFormatType.SignificantDigits)
            .HasMaxLength(50);

        builder.Property(p => p.SignificantDigits)
            .HasDefaultValue(3)
            .IsRequired();

        base.Configure(builder);
    }
}

public class PrepBatchSopConfig : BaseEntityTypeConfiguration<PrepBatchSop>
{
    public override void Configure(EntityTypeBuilder<PrepBatchSop> builder)
    {
        builder.ToTable("BatchSop");

        base.Configure(builder);
    }
}

public class AnalyticalBatchSopConfig : BaseEntityTypeConfiguration<AnalyticalBatchSop>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchSop> builder)
    {
        builder.ToTable("BatchSop");

        base.Configure(builder);
    }
}

public class ReagentPrepLogBatchSopConfig : BaseEntityTypeConfiguration<ReagentPrepLogBatchSop>
{
    public override void Configure(EntityTypeBuilder<ReagentPrepLogBatchSop> builder)
    {
        builder.ToTable("BatchSop");
        builder.HasIndex(p => new { p.LabAssetTypeId, p.EffectiveOn })
            .IsUnique();
            
        base.Configure(builder);
    }
}


public class ControlSampleSpecificationConfig : BaseEntityTypeConfiguration<ControlSampleSpecification>
{
    public override void Configure(EntityTypeBuilder<ControlSampleSpecification> builder)
    {
        builder.HasIndex(p => new { p.ControlSampleType, p.LabId });
        base.Configure(builder);
    }
}

public class LabAssetTypeConfig : BaseEntityTypeConfiguration<LabAssetType>
{
    public override void Configure(EntityTypeBuilder<LabAssetType> builder)
    {
        builder.HasIndex(p => new { p.Category, p.SubCategory, p.SubSubCategory, p.LabId })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class LabAssetConfig : BaseEntityTypeConfiguration<LabAsset>
{

    public override void Configure(EntityTypeBuilder<LabAsset> builder)
    {
        builder.HasIndex(p => new { p.NCTLId, p.LabAssetTypeId })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}


public class DurableLabAssetConfig : BaseEntityTypeConfiguration<DurableLabAsset>
{
    public override void Configure(EntityTypeBuilder<DurableLabAsset> builder)
    {
        builder.ToTable("LabAsset");
        builder
            .Property(p => p.Manufacturer)
            .HasColumnName("Manufacturer");
        base.Configure(builder);
    }
}

public class ReagentLabAssetConfig : BaseEntityTypeConfiguration<ReagentLabAsset>
{
    public override void Configure(EntityTypeBuilder<ReagentLabAsset> builder)
    {
        builder.ToTable("LabAsset");
        base.Configure(builder);
    }
}

public class PurchasedReagentLabAssetConfig : BaseEntityTypeConfiguration<PurchasedReagentLabAsset>
{
    public override void Configure(EntityTypeBuilder<PurchasedReagentLabAsset> builder)
    {
        builder.ToTable("LabAsset");
        builder
            .Property(p => p.Manufacturer)
            .HasColumnName("Manufacturer");
        base.Configure(builder);
    }
}

public class PreparedReagentLabAssetConfig : BaseEntityTypeConfiguration<PreparedReagentLabAsset>
{
    public override void Configure(EntityTypeBuilder<PreparedReagentLabAsset> builder)
    {
        builder.ToTable("LabAsset");
        base.Configure(builder);
    }
}

public class ReferenceStandardCompoundConfig : BaseEntityTypeConfiguration<ReferenceStandardCompound>
{
    public override void Configure(EntityTypeBuilder<ReferenceStandardCompound> builder)
    {
        builder.HasOne(rsc => rsc.LabAssetType)
                  .WithMany(lat => lat.ReferenceStandardCompounds)
                  .HasForeignKey(rsc => rsc.LabAssetTypeId);

        builder.HasOne(rsc => rsc.Analyte)
                  .WithMany()
                  .HasForeignKey(rsc => rsc.AnalyteId);

        base.Configure(builder);
    }
}

public class ReferenceStandardConcentrationConfig : BaseEntityTypeConfiguration<ReferenceStandardConcentration>
{
    public override void Configure(EntityTypeBuilder<ReferenceStandardConcentration> builder)
    {
        builder.HasOne(rsc => rsc.PurchasedReagentLabAsset)
              .WithMany(prla => prla.ReferenceStandardConcentrations)
              .HasForeignKey(rsc => rsc.PurchasedReagentLabAssetId);

        builder.HasIndex(rsc => new { rsc.PurchasedReagentLabAssetId, rsc.ReferenceStandardCompoundId })
              .IsUnique();

        base.Configure(builder);
    }
}

public class LabDocumentConfig : BaseEntityTypeConfiguration<LabDocument>
{
    public override void Configure(EntityTypeBuilder<LabDocument> builder)
    {
        builder.ToTable("LabDocument");
        base.Configure(builder);
    }
}

public class MiscLabDocumentConfig : BaseEntityTypeConfiguration<MiscLabDocument>
{
    public override void Configure(EntityTypeBuilder<MiscLabDocument> builder)
    {
        builder.ToTable("LabDocument");
        base.Configure(builder);
    }
}

public class InstrumentLabDocumentConfig : BaseEntityTypeConfiguration<InstrumentLabDocument>
{
    public override void Configure(EntityTypeBuilder<InstrumentLabDocument> builder)
    {

        var instrumentId = nameof(InstrumentLabDocument.InstrumentId);
        var documentType = nameof(InstrumentLabDocument.DocumentType);
        
        builder.ToTable("LabDocument");
        builder.HasIndex(instrumentId, documentType, "disc")
        .IsUnique()
        .HasFilter("[InstrumentId] IS NOT NULL AND [DocumentType] IS NOT NULL");
        base.Configure(builder);
    }
}

public class InstrumentTypeLabDocumentConfig : BaseEntityTypeConfiguration<InstrumentTypeLabDocument>
{
    public override void Configure(EntityTypeBuilder<InstrumentTypeLabDocument> builder)
    {
        var instrumentTypeId = nameof(InstrumentTypeLabDocument.InstrumentTypeId);
        var documentType = nameof(InstrumentTypeLabDocument.DocumentType);

        builder.ToTable("LabDocument");
        builder.HasIndex(instrumentTypeId, documentType, "disc")
        .IsUnique()
        .HasFilter("[InstrumentTypeId] IS NOT NULL AND [DocumentType] IS NOT NULL");
        base.Configure(builder);
    }
}

public class SopLabDocumentConfig : BaseEntityTypeConfiguration<SopLabDocument>
{
    public override void Configure(EntityTypeBuilder<SopLabDocument> builder)
    {
        var batchSopId = nameof(SopLabDocument.BatchSopId);
        var documentType = nameof(SopLabDocument.DocumentType);

        builder.ToTable("LabDocument");
        builder.HasIndex(batchSopId, documentType, "disc")
        .IsUnique()
        .HasFilter("[BatchSopId] IS NOT NULL AND [DocumentType] IS NOT NULL");
        base.Configure(builder);
    }
}

public class LabAssetLabDocumentConfig : BaseEntityTypeConfiguration<LabAssetLabDocument>
{
    public override void Configure(EntityTypeBuilder<LabAssetLabDocument> builder)
    {
        var labAssetId = nameof(LabAssetLabDocument.LabAssetId);
        var documentType = nameof(LabAssetLabDocument.DocumentType);

        builder.ToTable("LabDocument");
        builder.HasIndex(labAssetId, documentType, "disc")
        .IsUnique()
        .HasFilter("[LabAssetId] IS NOT NULL AND [DocumentType] IS NOT NULL");
        base.Configure(builder);
    }
}

public class LabAssetTypeLabDocumentConfig : BaseEntityTypeConfiguration<LabAssetTypeLabDocument>
{
    public override void Configure(EntityTypeBuilder<LabAssetTypeLabDocument> builder)
    {
        var labAssetTypeId = nameof(LabAssetTypeLabDocument.LabAssetTypeId);
        var documentType = nameof(LabAssetTypeLabDocument.DocumentType);

        builder.ToTable("LabDocument");
        builder.HasIndex(labAssetTypeId, documentType, "disc")
        .IsUnique()
        .HasFilter("[LabAssetTypeId] IS NOT NULL AND [DocumentType] IS NOT NULL");
        base.Configure(builder);
    }
}

public class LabDocumentVersionConfig : BaseEntityTypeConfiguration<LabDocumentVersion>
{
    public override void Configure(EntityTypeBuilder<LabDocumentVersion> builder)
    {
        base.Configure(builder);
        builder.HasIndex(ldv => new { ldv.LabDocumentId, ldv.EffectiveOn })
        .IsUnique()
        .HasDatabaseName("IX_LabDocumentVersion_EffectiveOn");
    }
}


public class PrepBatchSopControlSamplesConfig : BaseEntityTypeConfiguration<PrepBatchSopControlSample>
{
    public override void Configure(EntityTypeBuilder<PrepBatchSopControlSample> builder)
    {
        var sbpConverter = new ValueConverter<SopBatchPositionType, string>(
            v => v.ToString(),
            v => (SopBatchPositionType)Enum.Parse(typeof(SopBatchPositionType), v));

        builder.Property(e => e.SopBatchPositionType)
            .HasConversion(sbpConverter)
            .HasMaxLength(50)
            .IsRequired();

        builder
            .HasIndex(p => new { p.PrepBatchSopId, p.ControlSampleSpecificationId })
            .IsUnique()
            .HasFilter(null);

        base.Configure(builder);
    }
}

public class PrepBatchSopDupControlSamplesConfig : BaseEntityTypeConfiguration<PrepBatchSopDupControlSample>
{
    public override void Configure(EntityTypeBuilder<PrepBatchSopDupControlSample> builder)
    {
        base.Configure(builder);
    }
}



public class AnalyticalBatchSopControlSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchSopControlSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchSopControlSample> builder)
    {
        builder
            .HasIndex(p => new { p.ControlSampleSpecificationId, p.AnalyticalBatchSopId })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class ControlSampleAnalyteSopSpecificationConfig : BaseEntityTypeConfiguration<ControlSampleAnalyteSopSpecification>
{
    public override void Configure(EntityTypeBuilder<ControlSampleAnalyteSopSpecification> builder)
    {
        base.Configure(builder);
    }
}

public class PrepBatchControlSampleAnalyteSopSpecificationConfig : BaseEntityTypeConfiguration<PrepBatchControlSampleAnalyteSopSpecification>
{
    public override void Configure(EntityTypeBuilder<PrepBatchControlSampleAnalyteSopSpecification> builder)
    {
        builder.ToTable("ControlSampleAnalyteSopSpecification");
        base.Configure(builder);
    }
}

public class AnalyticalBatchControlAnalyteSopSpecificationConfig : BaseEntityTypeConfiguration<AnalyticalBatchControlAnalyteSopSpecification>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchControlAnalyteSopSpecification> builder)
    {
        builder.ToTable("ControlSampleAnalyteSopSpecification");
        base.Configure(builder);
    }
}



public class AnalyticalBatchSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchSample> builder)
    {
        base.Configure(builder);
    }
}

public class AnalyticalBatchPrepSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchPrepSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchPrepSample> builder)
    {
        builder.ToTable("AnalyticalBatchSample");
        base.Configure(builder);
    }
}



public class AnalyticalBatchPrepManifestSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchPrepManifestSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchPrepManifestSample> builder)
    {
        builder.ToTable("AnalyticalBatchSample");
        base.Configure(builder);
    }
}

public class AnalyticalBatchPrepControlSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchPrepControlSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchPrepControlSample> builder)
    {
        builder.ToTable("AnalyticalBatchSample");
    }
}

public class AnalyticalBatchPrepDupControlSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchPrepDupControlSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchPrepDupControlSample> builder)
    {
        builder.ToTable("AnalyticalBatchSample");
        base.Configure(builder);
    }
}


public class AnalyticalBatchControlSampleConfig : BaseEntityTypeConfiguration<AnalyticalBatchControlSample>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchControlSample> builder)
    {
        builder.ToTable("AnalyticalBatchSample");
        base.Configure(builder);
    }
}

public class AnalyticalBatchSampleAnalyteResultConfig : BaseEntityTypeConfiguration<AnalyticalBatchSampleAnalyteResult>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchSampleAnalyteResult> builder)
    {
        builder.HasOne(absar => absar.SampleAnalyteReportableResult)
            .WithMany(sarr => sarr.AnalyticalBatchSampleAnalyteResults)
            .HasForeignKey(absar => absar.SampleAnalyteReportableResultId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(absar => absar.AnalyticalBatchSopAnalyte)
            .WithMany()
            .HasForeignKey(absar => absar.AnalyticalBatchSopAnalyteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(absar => absar.AnalyticalBatchSample)
            .WithMany()
            .HasForeignKey(absar => absar.AnalyticalBatchSampleId)
            .OnDelete(DeleteBehavior.Restrict);

        base.Configure(builder);
    }
}

public class AnalyticalBatchSopAnalyteConfig : BaseEntityTypeConfiguration<AnalyticalBatchSopAnalyte>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatchSopAnalyte> builder)
    {
        builder.HasIndex(an => new { an.AnalyteId, an.AnalyticalBatchSopId })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class ComputedAnalyteConstituentConfig : BaseEntityTypeConfiguration<ComputedAnalyteConstituent>
{
    public override void Configure(EntityTypeBuilder<ComputedAnalyteConstituent> builder)
    {
        builder.HasIndex(cac => new { cac.AnalyticalBatchSopAnalyteId, cac.Cas })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class SopFieldConfig : BaseEntityTypeConfiguration<SopField>
{
    public override void Configure(EntityTypeBuilder<SopField> builder)
    {
        builder.HasIndex(p => new { p.Name, p.BatchSopId })
            .IsUnique()
            .HasFilter(null);

        builder.HasIndex(p => new { p.BatchSopId, p.Row, p.Column, p.Section })
            .IsUnique()
            .HasFilter(null);

        base.Configure(builder);
    }
}

public class TextSopFieldConfig : BaseEntityTypeConfiguration<TextSopField>
{
    public override void Configure(EntityTypeBuilder<TextSopField> builder)
    {
        builder.ToTable("SopField");

        base.Configure(builder);
    }
}

public class DateTimeSopFieldConfig : BaseEntityTypeConfiguration<DateTimeSopField>
{
    public override void Configure(EntityTypeBuilder<DateTimeSopField> builder)
    {
        builder.ToTable("SopField");
        builder.Property(p => p.DatePartOnly)
            .HasColumnName("DatePartOnly");
        base.Configure(builder);
    }
}

public class DoubleSopFieldConfig : BaseEntityTypeConfiguration<DoubleSopField>
{
    public override void Configure(EntityTypeBuilder<DoubleSopField> builder)
    {
        builder.ToTable("SopField");
        builder.Property(p => p.MaxDoubleValue)
            .HasColumnName("MaxDoubleValue");
        builder.Property(p => p.MinDoubleValue)
            .HasColumnName("MinDoubleValue");
        builder.Property(p => p.Precision)
            .HasColumnName("Precision");
        base.Configure(builder);
    }
}

public class LabAssetSopFieldConfig : BaseEntityTypeConfiguration<LabAssetSopField>
{
    public override void Configure(EntityTypeBuilder<LabAssetSopField> builder)
    {
        builder.ToTable("SopField");
        base.Configure(builder);
    }
}
public class InstrumentSopFieldConfig : BaseEntityTypeConfiguration<InstrumentTypeSopField>
{
    public override void Configure(EntityTypeBuilder<InstrumentTypeSopField> builder)
    {
        builder.ToTable("SopField");
        base.Configure(builder);
    }
}

public class RoleSopFieldConfig : BaseEntityTypeConfiguration<UserSopField>
{
    public override void Configure(EntityTypeBuilder<UserSopField> builder)
    {
        builder.ToTable("SopField");

        base.Configure(builder);
    }
}

public class SopEnumSopFieldFieldConfig : BaseEntityTypeConfiguration<SopEnumSopField>
{
    public override void Configure(EntityTypeBuilder<SopEnumSopField> builder)
    {
        builder.ToTable("SopField");

        base.Configure(builder);
    }
}


public class TableColumnTextSopFieldConfig : BaseEntityTypeConfiguration<TableColumnTextSopField>
{
    public override void Configure(EntityTypeBuilder<TableColumnTextSopField> builder)
    {
        builder.ToTable("SopField");

        base.Configure(builder);
    }
}

public class TableColumnIntSopFieldConfig : BaseEntityTypeConfiguration<TableColumnIntSopField>
{
    public override void Configure(EntityTypeBuilder<TableColumnIntSopField> builder)
    {
        builder.ToTable("SopField");

        base.Configure(builder);
    }
}

public class TableColumnDoubleSopFieldConfig : BaseEntityTypeConfiguration<TableColumnDoubleSopField>
{
    public override void Configure(EntityTypeBuilder<TableColumnDoubleSopField> builder)
    {
        builder.ToTable("SopField");
        builder.Property(p => p.MaxDoubleValue)
            .HasColumnName("MaxDoubleValue");
        builder.Property(p => p.MinDoubleValue)
            .HasColumnName("MinDoubleValue");
        builder.Property(p => p.Precision)
            .HasColumnName("Precision");

        base.Configure(builder);
    }
}

public class TableColumnDateTimeFieldConfig : BaseEntityTypeConfiguration<TableColumnDateTimeField>
{
    public override void Configure(EntityTypeBuilder<TableColumnDateTimeField> builder)
    {
        builder.ToTable("SopField");
        builder.Property(p => p.DatePartOnly)
            .HasColumnName("DatePartOnly");
        base.Configure(builder);
    }
}

public class ReagentLabAssetSopFieldConfig : BaseEntityTypeConfiguration<ReagentLabAssetSopField>
{
    public override void Configure(EntityTypeBuilder<ReagentLabAssetSopField> builder)
    {
        builder.ToTable("SopField");
        base.Configure(builder);
    }
}


public class BatchConfig : BaseEntityTypeConfiguration<Batch>
{
    public override void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.HasIndex(p => new { p.LabBatchId, p.LabId }).IsUnique();
        base.Configure(builder);
    }
}

public class PrepBatchConfig : BaseEntityTypeConfiguration<PrepBatch>
{
    public override void Configure(EntityTypeBuilder<PrepBatch> builder)

    {
        builder.ToTable("Batch");

        base.Configure(builder);
    }
}

public class AnalyticalBatchConfig : BaseEntityTypeConfiguration<AnalyticalBatch>
{
    public override void Configure(EntityTypeBuilder<AnalyticalBatch> builder)
    {
        builder.ToTable("Batch");

        base.Configure(builder);
    }
}

public class ReagentPrepLogBatchConfig : BaseEntityTypeConfiguration<ReagentPrepLogBatch>
{
    public override void Configure(EntityTypeBuilder<ReagentPrepLogBatch> builder)
    {
        builder.ToTable("Batch");
        
        base.Configure(builder);
    }
}


public class BatchObjectConfig : BaseEntityTypeConfiguration<BatchObject>
{
    public override void Configure(EntityTypeBuilder<BatchObject> builder)
    {
        builder.HasIndex(p => new { p.SopFieldId, p.BatchId }).IsUnique();
        base.Configure(builder);
    }
}

public class PrepBatchSampleConfig : BaseEntityTypeConfiguration<PrepBatchSample>
{
    public override void Configure(EntityTypeBuilder<PrepBatchSample> builder)
    {
        base.Configure(builder);
    }
}

public class PrepBatchManifestSampleConfig : BaseEntityTypeConfiguration<PrepBatchManifestSample>
{
    public override void Configure(EntityTypeBuilder<PrepBatchManifestSample> builder)
    {
        builder.ToTable("PrepBatchSample");

        base.Configure(builder);
    }
}

public class PrepBatchControlSampleConfig : BaseEntityTypeConfiguration<PrepBatchControlSample>
{
    public override void Configure(EntityTypeBuilder<PrepBatchControlSample> builder)
    {
        builder.ToTable("PrepBatchSample");

        base.Configure(builder);
    }
}

public class PrepBatchDupControlSampleConfig : BaseEntityTypeConfiguration<PrepBatchDupControlSample>
{
    public override void Configure(EntityTypeBuilder<PrepBatchDupControlSample> builder)
    {
        builder.ToTable("PrepBatchSample");

        base.Configure(builder);
    }
} 



public class LabAssetBatchObjectConfig : BaseEntityTypeConfiguration<LabAssetBatchObject>
{
    public override void Configure(EntityTypeBuilder<LabAssetBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}


public class InstrumentBatchObjectConfig : BaseEntityTypeConfiguration<InstrumentBatchObject>
{
    public override void Configure(EntityTypeBuilder<InstrumentBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}

public class TextBatchObjectConfig : BaseEntityTypeConfiguration<TextBatchObject>
{
    public override void Configure(EntityTypeBuilder<TextBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}

public class DateTimeBatchObjectConfig : BaseEntityTypeConfiguration<DateTimeBatchObject>
{
    public override void Configure(EntityTypeBuilder<DateTimeBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}

public class UserBatchObjectConfig : BaseEntityTypeConfiguration<UserBatchObject>
{
    public override void Configure(EntityTypeBuilder<UserBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}

public class SopEnumBatchObjectConfig : BaseEntityTypeConfiguration<SopEnumBatchObject>
{
    public override void Configure(EntityTypeBuilder<SopEnumBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}

public class ReagentLabAssetBatchObjectConfig : BaseEntityTypeConfiguration<LabAssetBatchObject.ReagentLabAssetBatchObject>
{
    public override void Configure(EntityTypeBuilder<LabAssetBatchObject.ReagentLabAssetBatchObject> builder)
    {
        builder.ToTable("BatchObject");
        base.Configure(builder);
    }
}


public class ManifestSampleTypePrepBatchSopConfig : EffectDateEntityTypeConfiguration<ManifestSampleTypePrepBatchSop>
{
    public override void Configure(EntityTypeBuilder<ManifestSampleTypePrepBatchSop> builder)
    {
        builder.HasIndex(m => new
        {
            m.ManifestSampleTypeId,
            m.AssayId,
            m.PrepBatchSopId,
            m.EffectiveOn
        }).IsUnique();

        builder.HasOne(m => m.ManifestSampleType)
            .WithMany()
            .HasForeignKey(m => m.ManifestSampleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Assay)
            .WithMany()
            .HasForeignKey(m => m.AssayId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.PrepBatchSop)
            .WithMany()
            .HasForeignKey(m => m.PrepBatchSopId)
            .OnDelete(DeleteBehavior.Restrict);

        base.Configure(builder);
    }
}

public class PrepBatchSopAnalyticalBatchSopConfig : EffectDateEntityTypeConfiguration<PrepBatchSopAnalyticalBatchSop>
{
    public override void Configure(EntityTypeBuilder<PrepBatchSopAnalyticalBatchSop> builder)
    {
        builder.HasIndex(p => new { p.PrepBatchSopId, p.AnalyticalBatchSopId, p.EffectiveOn })
            .IsUnique().HasFilter(null);
        base.Configure(builder);
    }
}

//public class ReasonConfig : EffectDateEntityTypeConfiguration<Reason>
//{
//    public override void Configure(EntityTypeBuilder<Reason> builder)
//    {
//        //builder.ToTable("Reason");
//        builder.HasIndex(r => new { r.LabId, r.Name }).IsUnique();
//        base.Configure(builder);
//    }
//}

public class AssayConfig : BaseEntityTypeConfiguration<Assay>
{
    public override void Configure(EntityTypeBuilder<Assay> builder)
    {
        builder.HasIndex(p => new { p.LabId, p.Slug })
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Slug)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        // Configure many-to-many relationship with AssayBundle
        builder.HasMany(a => a.AssayBundle)
            .WithMany(ab => ab.Assays)
            .UsingEntity<Dictionary<string, object>>(
                "AssayBundleAssay",
                j => j.HasOne<AssayBundle>().WithMany().HasForeignKey("AssayBundleId"),
                j => j.HasOne<Assay>().WithMany().HasForeignKey("AssayId"),
                j =>
                {
                    j.HasKey("AssayId", "AssayBundleId");
                    j.ToTable("AssayBundleAssay");
                    j.HasIndex("AssayId", "AssayBundleId").IsUnique();
                });

        base.Configure(builder);
    }
}

public class AssayBundleConfig : BaseEntityTypeConfiguration<AssayBundle>
{
    public override void Configure(EntityTypeBuilder<AssayBundle> builder)
    {
        builder.HasIndex(p => new { p.LabId, p.Slug })
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Slug)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(ab => ab.TestCategory)
            .WithMany()
            .HasForeignKey(ab => ab.TestCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        base.Configure(builder);
    }
}

public class SampleAssayConfig : BaseEntityTypeConfiguration<SampleAssay>
{
    public override void Configure(EntityTypeBuilder<SampleAssay> builder)
    {
        // Unique constraint: Only one SampleAssay per Sample+Assay combination
        builder.HasIndex(p => new { p.SampleId, p.AssayId })
            .IsUnique();

        builder.HasOne(sa => sa.Sample)
            .WithMany()
            .HasForeignKey(sa => sa.SampleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sa => sa.Assay)
            .WithMany()
            .HasForeignKey(sa => sa.AssayId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sa => sa.PrepBatchSop)
            .WithMany()
            .HasForeignKey(sa => sa.PrepBatchSopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sa => sa.AnalyticalBatchSop)
            .WithMany()
            .HasForeignKey(sa => sa.AnalyticalBatchSopId)
            .OnDelete(DeleteBehavior.Restrict);

        base.Configure(builder);
    }
}

public class SampleAnalyteReportableResultConfig : BaseEntityTypeConfiguration<SampleAnalyteReportableResult>
{
    public override void Configure(EntityTypeBuilder<SampleAnalyteReportableResult> builder)
    {
        // Unique constraint: Only one reportable result per SampleAssay+Analyte combination
        builder.HasIndex(p => new { p.SampleAssayId, p.AnalyteId })
            .IsUnique();

        builder.HasOne(sarr => sarr.SampleAssay)
            .WithMany(sa => sa.SampleAnalyteReportableResults)
            .HasForeignKey(sarr => sarr.SampleAssayId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sarr => sarr.Analyte)
            .WithMany()
            .HasForeignKey(sarr => sarr.AnalyteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.AverageResult)
            .HasColumnType("float");

        builder.Property(p => p.ContainerResult)
            .HasColumnType("float");

        builder.Property(p => p.ServingResult)
            .HasColumnType("float");

        builder.Property(p => p.LLoq)
            .HasColumnType("float");

        builder.Property(p => p.ULoq)
            .HasColumnType("float");

        builder.Property(p => p.ActionLimit)
            .HasColumnType("float");

        builder.Property(p => p.ServingLimitMg)
            .HasColumnType("float");

        builder.Property(p => p.ContainerLimitMg)
            .HasColumnType("float");

        builder.Property(p => p.StdDev)
            .HasColumnType("float");

        builder.Property(p => p.Rsd)
            .HasColumnType("float");

        builder.Property(p => p.Rpd)
            .HasColumnType("float");

        builder.Property(p => p.PercentScaling)
            .HasColumnType("float");

        builder.Property(p => p.PotencyTargetDifference)
            .HasColumnType("float");

        builder.Property(p => p.PotencyTargetLow)
            .HasColumnType("real");

        builder.Property(p => p.PotencyTargetHigh)
            .HasColumnType("real");

        base.Configure(builder);
    }
}

public class AssayRequestConfig : BaseEntityTypeConfiguration<AssayRequest>
{
    public override void Configure(EntityTypeBuilder<AssayRequest> builder)
    {
        builder.Property(p => p.RequestedOn)
            .HasDefaultValue(DateTime.MinValue);

        base.Configure(builder);
    }
}

public class SopProcedureConfig : BaseEntityTypeConfiguration<SopProcedure>
{
    public override void Configure(EntityTypeBuilder<SopProcedure> builder)
    {
        base.Configure(builder);
    }
}

public class SopProcedureItemConfig : BaseEntityTypeConfiguration<SopProcedureItem>
{
    public override void Configure(EntityTypeBuilder<SopProcedureItem> builder)
    {
        base.Configure(builder);
    }
}

public class SopEnumTypeConfig : BaseEntityTypeConfiguration<SopEnumType>
{
    public override void Configure(EntityTypeBuilder<SopEnumType> builder)
    {
        builder
            .HasIndex(b => b.Name)
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class SopEnumItemConfig : BaseEntityTypeConfiguration<SopEnumItem>
{
    public override void Configure(EntityTypeBuilder<SopEnumItem> builder)
    {
        builder
            .HasIndex(b => b.Name)
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class SopEnumTypeSopEnumItemConfig : BaseEntityTypeConfiguration<SopEnumTypeSopEnumItem>
{
    public override void Configure(EntityTypeBuilder<SopEnumTypeSopEnumItem> builder)
    {
        builder
            .HasIndex(b => new { b.BatchSopId, b.SopEnumTypeId, b.SopEnumItemId })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class InstrumentFileConfig : BaseEntityTypeConfiguration<InstrumentFile>
{
    public override void Configure(EntityTypeBuilder<InstrumentFile> builder)
    {
        base.Configure(builder);
    }
}

public class InstrumentSampleConfig : BaseEntityTypeConfiguration<InstrumentSample>
{
    public override void Configure(EntityTypeBuilder<InstrumentSample> builder)
    {
        base.Configure(builder);
    }
}

public class InstrumentSampleAnalyteConfig : BaseEntityTypeConfiguration<InstrumentSampleAnalyte>
{
    public override void Configure(EntityTypeBuilder<InstrumentSampleAnalyte> builder)
    {
        base.Configure(builder);
    }
}

public class FileParserConfig : BaseEntityTypeConfiguration<FileParser>
{
    public override void Configure(EntityTypeBuilder<FileParser> builder)
    {
        builder
            .HasIndex(fp => new { fp.InstrumentTypeId, fp.Version })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class FileParserFieldConfig : BaseEntityTypeConfiguration<FileParserField>
{
    public override void Configure(EntityTypeBuilder<FileParserField> builder)
    {
        builder
            .HasIndex(fpf => new { fpf.FileParserId, fpf.FieldName, fpf.SectionOrTableName })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class NavMenuItemConfig : BaseEntityTypeConfiguration<NavMenuItem>
{
    public override void Configure(EntityTypeBuilder<NavMenuItem> builder)
    {
        builder
            .HasOne(mi => mi.ParentItem)
            .WithMany(mi => mi.ChildItems);

        builder
            .HasIndex(mi => new { mi.LabId, mi.MenuKey, mi.Slug })
            .IsUnique()
            .HasFilter(null);

        base.Configure(builder);
    }
}

public class
    EffectiveManifestSampleTypePrepBatchSopViewConfig : IEntityTypeConfiguration<
        EffectiveManifestSampleTypePrepBatchSopView>
{
    public void Configure(EntityTypeBuilder<EffectiveManifestSampleTypePrepBatchSopView> builder)
    {
        builder.HasNoKey().ToView("EffectiveManifestSampleTypePrepBatchSopView");
    }
}
public class UserDoCConfig : BaseEntityTypeConfiguration<UserDoC>
{
    public override void Configure(EntityTypeBuilder<UserDoC> builder)
    {
        base.Configure(builder);

        // Unique constraint to prevent duplicate DoC entries for same user/type/date
        builder.HasIndex(ud => new { ud.UserId, ud.DoCTypeId, ud.EffectiveDate })
            .IsUnique()
            .HasFilter(null);

        builder.HasOne(au => au.User)
            .WithMany(x => x.UserDoCs)
            .HasForeignKey(x => x.UserId);
    }
}
public class DoCTypeConfig : BaseEntityTypeConfiguration<DoCType>
{
    public override void Configure(EntityTypeBuilder<DoCType> builder)
    {
        base.Configure(builder);
        builder.HasMany(tc => tc.UserDoCs)
            .WithOne(t => t.DoCType)
             .HasForeignKey(b => b.DoCTypeId);
    }
}

public class EffectivePrepBatchSopAnalyticalBatchSopViewConfig : IEntityTypeConfiguration<EffectivePrepBatchSopAnalyticalBatchSopView>
{
    public void Configure(EntityTypeBuilder<EffectivePrepBatchSopAnalyticalBatchSopView> builder)
    {
        builder.HasNoKey().ToView("EffectivePrepBatchSopAnalyticalBatchSopView");
    }
}

//public class PricingConfig : BaseEntityTypeConfiguration<Pricing>
//{
//    public override void Configure(EntityTypeBuilder<Pricing> builder)
//    {
//        builder.Property(p => p.Price).HasPrecision(7, 2);
//        builder.HasIndex(p => new { p.PanelId }).IsUnique();
//        builder.HasOne(p => p.Panel)
//            .WithOne(p => p.Pricing)
//            .HasForeignKey<Pricing>(p => p.PanelId);
//    }
//}
//public class ClientPricingConfig : BaseEntityTypeConfiguration<ClientPricing>
//{
//    public override void Configure(EntityTypeBuilder<ClientPricing> builder)
//    {
//        base.Configure(builder);
//        builder.HasIndex(cp => new { cp.ClientId, cp.PanelId }).IsUnique();
//        builder.HasOne(c => c.Client)
//            .WithMany(p => p.ClientPricings)
//            .HasForeignKey(p => p.ClientId);

//        builder.HasOne(p => p.Panel)
//            .WithMany(cp => cp.ClientPricings)
//            .HasForeignKey(cp => cp.PanelId);
//    }
//}
public class UserLabConfig : BaseEntityTypeConfiguration<UserLab>
{
    public override void Configure(EntityTypeBuilder<UserLab> builder)
    {
        base.Configure(builder);

        // Unique constraint to prevent duplicate user-lab assignments
        builder.HasIndex(ul => new { ul.AspNetUserId, ul.LabId })
            .IsUnique()
            .HasFilter(null);

        builder.HasOne(u => u.User)
            .WithMany(ul => ul.UserLabs)
            .HasForeignKey(asp => asp.AspNetUserId);

        builder.HasOne(l => l.Lab)
            .WithMany(ul => ul.UserLabs)
            .HasForeignKey(l => l.LabId);
    }
}

public class UserLabRoleConfig : BaseEntityTypeConfiguration<UserLabRole>
{
    public override void Configure(EntityTypeBuilder<UserLabRole> builder)
    {
        // Unique constraint on UserId, LabId, RoleId
        builder.HasIndex(ulr => new { ulr.UserId, ulr.LabId, ulr.RoleId })
            .IsUnique()
            .HasFilter(null);

        // Navigation properties with No Action cascade deletes
        builder.HasOne(ulr => ulr.User)
            .WithMany(u => u.UserLabRoles)
            .HasForeignKey(ulr => ulr.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ulr => ulr.Lab)
            .WithMany(l => l.UserLabRoles)
            .HasForeignKey(ulr => ulr.LabId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ulr => ulr.Role)
            .WithMany(r => r.UserLabRoles)
            .HasForeignKey(ulr => ulr.RoleId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ulr => ulr.GrantedBy)
            .WithMany()
            .HasForeignKey(ulr => ulr.GrantedByUserId)
            .OnDelete(DeleteBehavior.NoAction);

        base.Configure(builder);
    }
}

public class ApplicationUserConfig : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // Explicitly state there's no LabId shadow property
        builder.Ignore("LabId");
        
        // Also ignore Lab navigation property if EF tries to create it
        builder.Ignore("Lab");
        
        // Navigation properties for lab-specific roles and permissions
        builder.HasMany(u => u.UserLabRoles)
            .WithOne(ulr => ulr.User)
            .HasForeignKey(ulr => ulr.UserId)
            .OnDelete(DeleteBehavior.NoAction);
            
        builder.HasMany(u => u.UserLabPermissions)
            .WithOne(ulp => ulp.User)
            .HasForeignKey(ulp => ulp.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class UserLabPermissionConfig : BaseEntityTypeConfiguration<UserLabPermission>
{
    public override void Configure(EntityTypeBuilder<UserLabPermission> builder)
    {
        // Unique constraint on UserId, LabId, PermissionName
        builder.HasIndex(ulp => new { ulp.UserId, ulp.LabId, ulp.PermissionName })
            .IsUnique()
            .HasFilter(null);

        // Navigation properties with No Action cascade deletes
        builder.HasOne(ulp => ulp.User)
            .WithMany(u => u.UserLabPermissions)
            .HasForeignKey(ulp => ulp.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ulp => ulp.Lab)
            .WithMany(l => l.UserLabPermissions)
            .HasForeignKey(ulp => ulp.LabId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ulp => ulp.GrantedBy)
            .WithMany()
            .HasForeignKey(ulp => ulp.GrantedByUserId)
            .OnDelete(DeleteBehavior.NoAction);

        base.Configure(builder);
    }
}

public class ApplicationRoleConfig : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        // Navigation property for lab-specific role assignments
        builder.HasMany(r => r.UserLabRoles)
            .WithOne(ulr => ulr.Role)
            .HasForeignKey(ulr => ulr.RoleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class SopAnalysisReviewComponentConfig : BaseEntityTypeConfiguration<SopAnalysisReviewComponent>
{
    public override void Configure(EntityTypeBuilder<SopAnalysisReviewComponent> builder)
    {
        builder.ToTable("SopAnalysisReviewComponent");
        builder
            .HasIndex(s => new { s.AnalyticalBatchSopId, s.ComponentName, s.DisplayName })
            .IsUnique()
            .HasFilter(null);

        base.Configure(builder);
    }
}

public class DBEnumConfig : BaseEntityTypeConfiguration<DBEnum>
{
    public override void Configure(EntityTypeBuilder<DBEnum> builder)
    {
        builder.ToTable("DBEnum");
        builder
            .HasIndex(p => new { p.LabId, p.Enum, p.Name})
            .IsUnique()
            .HasFilter(null);

        base.Configure(builder);
    }
}


public class LabAssetVendorConfig : BaseEntityTypeConfiguration<LabAssetVendor>
{
    public override void Configure(EntityTypeBuilder<LabAssetVendor> builder)
    {
        builder
            .HasIndex(b => new { b.Name, b.LabId })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}

public class DefaultManifestSampleTypeConfig : BaseEntityTypeConfiguration<DefaultManifestSampleType>
{
    public override void Configure(EntityTypeBuilder<DefaultManifestSampleType> builder)
    {
        builder
            .HasIndex(b => new
            { 
                b.ManifestSampleTypeId,
                b.LabId,
                b.AnalyteId,
                b.ItemTypeId,
                b.ItemCategoryId,
                b.ClientLicenseTypeId,
                b.ClientLicenseCategoryId,
                b.TestCategoryId,
                b.PotencyCategoryId,
                b.Inhaled,
                b.Solvent
            })
            .IsUnique()
            .HasFilter(null);
        base.Configure(builder);
    }
}