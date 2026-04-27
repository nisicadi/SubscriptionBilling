using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SubscriptionBilling.API.Endpoints;
using SubscriptionBilling.API.Middleware;
using SubscriptionBilling.Application;
using SubscriptionBilling.Infrastructure;
using SubscriptionBilling.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

// app.UseHttpsRedirection();
app.UseExceptionHandler();
app.UseInfrastructure();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Debug endpoints
    app.MapGet("/debug/invoices", async (AppDbContext db) =>
        Results.Ok(await db.Invoices.ToListAsync()));

    app.MapGet("/debug/customers", async (AppDbContext db) =>
        Results.Ok(await db.Customers.ToListAsync()));

    app.MapGet("/debug/subscriptions", async (AppDbContext db) =>
        Results.Ok(await db.Subscriptions.ToListAsync()));

    app.MapGet("/debug/outbox", async (AppDbContext db) =>
        Results.Ok(await db.OutboxMessages.ToListAsync()));
}

app.MapPlanEndpoints();
app.MapCustomerEndpoints();
app.MapSubscriptionEndpoints();
app.MapInvoiceEndpoints();

app.Run();
