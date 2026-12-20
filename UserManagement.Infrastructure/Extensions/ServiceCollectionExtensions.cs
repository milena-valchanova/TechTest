using Microsoft.EntityFrameworkCore;
using UserManagement.Data;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSqlServerSupport(this IServiceCollection services, string connectionString)
        => services.AddScoped(sp =>
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
            optionsBuilder.UseSqlServer(
                connectionString,
                op => op.MigrationsAssembly("UserManagement.Infrastructure"));
            return optionsBuilder.Options;
        });
}
