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
        var connectionString = configuration.GetConnectionString(dbKey);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // this flow should be used only when CI is creating migration bundle
            Console.WriteLine("Connection string is not defined. Using InMemory Database.");
            optionsBuilder.UseInMemoryDatabase("UserManagement.InMemeory.DB");
            return new DataContext(optionsBuilder.Options);
        }

        optionsBuilder.UseSqlServer(
            connectionString,
            sql => sql.MigrationsAssembly(
                typeof(AssemblyResolver).Assembly
            )
        );
        return new DataContext(optionsBuilder.Options);
    }
}
