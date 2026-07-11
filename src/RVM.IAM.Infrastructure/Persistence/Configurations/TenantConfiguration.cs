using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RVM.IAM.Domain.Tenants;

namespace RVM.IAM.Infrastructure.Persistence.Configurations
{
    public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("tenants");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                   .HasConversion(id => id.Value, v => new TenantId(v))
                   .ValueGeneratedNever()
                   .HasColumnName("id");

            builder.Property(t => t.Name)
                   .HasConversion(n => n.Value, v => TenantName.Create(v))
                   .HasMaxLength(100)
                   .HasColumnName("name");

            builder.Property(t => t.Slug)
                   .HasConversion(s => s.Value, v => Slug.Create(v))
                   .HasMaxLength(63)
                   .HasColumnName("slug");

            builder.Property(t => t.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20)
                   .HasColumnName("status");

            builder.HasIndex(t => t.Slug).IsUnique();

            // Domain events are ephemeral and must not be persisted
            builder.Ignore(t => t.DomainEvents);
        }
    }
}
