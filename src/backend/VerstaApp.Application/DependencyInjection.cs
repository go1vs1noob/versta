using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using VerstaApp.Application.Orders;
using VerstaApp.Application.Orders.Validation;

namespace VerstaApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }
}
