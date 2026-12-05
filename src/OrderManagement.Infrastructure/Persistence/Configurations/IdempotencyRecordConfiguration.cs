using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

public class IdempotencyRecordConfiguration
    : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.ToTable("IdempotencyRecords");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Scope)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Key)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.RequestHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.ResponseBody)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.ResponseStatusCode);

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.Scope,
            x.Key
        })
            .IsUnique()
            .HasDatabaseName(
                "UX_IdempotencyRecords_Scope_Key");

        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName(
                "IX_IdempotencyRecords_ExpiresAt");
    }
}
