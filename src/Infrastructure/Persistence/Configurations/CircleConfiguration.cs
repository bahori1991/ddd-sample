using Api.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Infrastructure.Persistence.Configurations;

public sealed class CircleConfiguration : IEntityTypeConfiguration<CircleRecord>
{
    public void Configure(EntityTypeBuilder<CircleRecord> b)
    {
        b.ToTable("circles");
        b.HasKey(c => c.Id);
        b.Property(c => c.Id).UseIdentityByDefaultColumn();
        b.Property(c => c.Name).HasMaxLength(20).IsRequired();
        b.HasIndex(c => c.Name).IsUnique();
        b.HasMany(c => c.Members)
            .WithOne(m => m.Circle)
            .HasForeignKey(m => m.CircleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
