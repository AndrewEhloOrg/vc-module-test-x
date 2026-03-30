using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VirtoCommerce.TestX.Data.Repositories;

namespace VirtoCommerce.TestX.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestXDbContext>
{
    public TestXDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestXDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestXDbContext(builder.Options);
    }
}
