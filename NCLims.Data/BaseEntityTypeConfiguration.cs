using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NCLims.Models;

namespace NCLims.Data;

public abstract class BaseEntityTypeConfiguration<T> : IEntityTypeConfiguration<T>
    where T : BaseModel
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property<DateTime>("CreatedOn")
            .IsRequired()
            .HasDefaultValueSql("getutcdate()")
            .ValueGeneratedOnAdd();
        builder.Property<DateTime>("ModifiedOn")
            .IsRequired()
            .HasDefaultValueSql("getutcdate()")
            .ValueGeneratedOnAddOrUpdate();
        builder.Property<int?>("ModifiedBy");
        builder.Property<byte[]>("Rowversion")
            .IsRowVersion();
        builder.Property(p => p.Active)
            .HasDefaultValue(true)
            .ValueGeneratedOnAdd();
        builder.Property(p => p.Deleted)
            .HasDefaultValue(false)
            .ValueGeneratedOnAdd();
    }
}

public abstract class EffectDateEntityTypeConfiguration<T> : BaseEntityTypeConfiguration<T>, IEntityTypeConfiguration<T>
    where T : EffectiveDateBaseModel
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(p=> p.EffectiveOn)
            .HasDefaultValue(new DateTime(2020, 1, 1))
            .ValueGeneratedOnAdd();
        
        base.Configure(builder);
    }
}
