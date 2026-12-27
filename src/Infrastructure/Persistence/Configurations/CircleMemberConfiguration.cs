using Api.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Infrastructure.Persistence.Configurations;

public sealed class CircleMemberConfiguration : IEntityTypeConfiguration<CircleMemberRecord>
{
    public void Configure(EntityTypeBuilder<CircleMemberRecord> b)
    {
        b.ToTable("circle_members");
        b.HasKey(m => new { m.CircleId, m.UserId });
    }
}
