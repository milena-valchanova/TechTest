using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using UserManagement.Data;
using UserManagement.Infrastructure;

namespace UserManagement.Web;

public class DataContextDesignFactory : IDesignTimeDbContextFactory<DataContext>
{
    public DataContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", true)
            .AddEnvironmentVariables()
            .AddUserSecrets(typeof(DataContextDesignFactory).Assembly, true)
            .Build();

        var optionsBuilder =
            new DbContextOptionsBuilder<DataContext>();

        var dbKey = "UsersManagementDb";
        var connectionString = configuration.GetConnectionString(dbKey)
            ?? "Server=localhost;Database=UserManagementDb;Integrated Security=True;TrustServerCertificate=True";

        optionsBuilder.UseSqlServer(
            connectionString,
            sql => sql.MigrationsAssembly(
                typeof(AssemblyResolver).Assembly
            )
        );
        return new DataContext(optionsBuilder.Options);
    }
}
