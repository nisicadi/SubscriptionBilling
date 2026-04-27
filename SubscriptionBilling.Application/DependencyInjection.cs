using Microsoft.Extensions.DependencyInjection;
using SubscriptionBilling.Application.Customers.CreateCustomer;

namespace SubscriptionBilling.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<CreateCustomerCommandHandler>());

        return services;
    }
}
