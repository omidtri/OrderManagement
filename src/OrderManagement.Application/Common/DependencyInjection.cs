using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Features.Logic;
using OrderManagement.Application.Features.Services;
using System.Reflection;

namespace OrderManagement.Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(
        Assembly.GetExecutingAssembly());

        services.AddScoped<OrderService>();
        services.AddScoped<AuthService>();

        return services;
    }
}