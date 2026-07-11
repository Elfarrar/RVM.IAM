using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RVM.IAM.Infrastructure.Persistence
{
    public sealed class IamDbContextFactory : IDesignTimeDbContextFactory<IamDbContext>
    {
        public IamDbContext CreateDbContext(string[] args)
        {
            var cs = Environment.GetEnvironmentVariable("IAM_DB_CONNECTION")
                     ?? "Host=localhost;Port=5432;Database=rvm_iam;Username=iam;Password=iam_dev_pwd";

            var optionsBuilder = new DbContextOptionsBuilder<IamDbContext>();
            optionsBuilder.UseNpgsql(cs);

            return new IamDbContext(optionsBuilder.Options);
        }
    }
}
