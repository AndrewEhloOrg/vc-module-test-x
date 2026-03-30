using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VirtoCommerce.TestX.Data.Repositories;

namespace VirtoCommerce.TestX.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestXDbContext>
{
    public TestXDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestXDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestXDbContext(builder.Options);
    }
}
