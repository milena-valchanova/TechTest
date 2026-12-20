using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using UserManagement.Data;

namespace UserManagement.Infrastructure;

public class DataContextDesignFactory : IDesignTimeDbContextFactory<DataContext>
{
    public DataContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<DataContext>();

        optionsBuilder.UseSqlServer(
            sql => sql.MigrationsAssembly(
                typeof(DataContextDesignFactory).Assembly.FullName
            )
        );
        return new DataContext(optionsBuilder.Options);
    }
}
