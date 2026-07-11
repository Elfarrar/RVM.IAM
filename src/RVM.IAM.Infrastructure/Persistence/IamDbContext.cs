using Microsoft.EntityFrameworkCore;
using RVM.IAM.Domain.Tenants;

namespace RVM.IAM.Infrastructure.Persistence
{
    public sealed class IamDbContext : DbContext
    {
        public IamDbContext(DbContextOptions<IamDbContext> options) : base(options) { }

        // Use expression-bodied getter to avoid CS8618 when TreatWarningsAsErrors is on
        public DbSet<Tenant> Tenants => Set<Tenant>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IamDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
