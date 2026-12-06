using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Features.Logic;
using OrderManagement.Infrastructure.Features.Logic;
using OrderManagement.Infrastructure.Persistence.Context;
using OrderManagement.Infrastructure.Security;

namespace OrderManagement.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);

                    sqlOptions.CommandTimeout(30);
                });
        });

        services.AddScoped<UnitOfWork.UnitOfWork>();

        services.AddScoped<IOrderLogic, OrderLogic>();
        services.AddScoped<IAuthLogic, AuthLogic>();
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();

        return services;
    }
}