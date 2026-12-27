using Api.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> b)
        {
            b.ToTable("users");
            b.HasKey(u => u.Id);
            b.Property(u => u.Id)
                .HasConversion(id => id.Value, v => UserId.Create(v))
                .UseIdentityByDefaultColumn();
            b.Property<UserName>("Name")
                .HasConversion(n => n.Value, v => UserName.Create(v))
                .HasMaxLength(100);
            b.HasIndex("Name").IsUnique();
        }
    }
}
