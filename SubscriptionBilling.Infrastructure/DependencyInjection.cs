using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Infrastructure.BackgroundJobs;
using SubscriptionBilling.Infrastructure.Idempotency;
using SubscriptionBilling.Infrastructure.Outbox;
using SubscriptionBilling.Infrastructure.Persistence;
using SubscriptionBilling.Infrastructure.Persistence.Repositories;

namespace SubscriptionBilling.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<OutboxInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseInMemoryDatabase("SubscriptionBilling");
            options.AddInterceptors(sp.GetRequiredService<OutboxInterceptor>());
        });

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIdempotencyRepository, IdempotencyRepository>();

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseInMemoryStorage());

        services.AddHangfireServer();

        return services;
    }

    public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app)
    {
        app.UseHangfireDashboard("/hangfire");

        using (var scope = app.ApplicationServices.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            DataSeeder.Seed(context);
        }

        RecurringJob.AddOrUpdate<BillingCycleJob>(
            "billing-cycle",
            job => job.Execute(CancellationToken.None),
            Cron.Hourly);

        RecurringJob.AddOrUpdate<OutboxProcessor>(
            "outbox-processor",
            job => job.Execute(CancellationToken.None),
            Cron.Minutely);

        return app;
    }
}
