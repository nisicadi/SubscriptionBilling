# Subscription Billing System

A backend implementation of a subscription billing system built with **DDD**, **Clean Architecture**, and **CQRS** in C# / .NET 10.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

---

## Running the API

```bash
dotnet run --project SubscriptionBilling.API
```

Interactive docs (Scalar) are available at `http://localhost:5122/scalar/v1`.

The Hangfire dashboard (background job monitor) is available at `http://localhost:5122/hangfire`.

## Running the tests

```bash
dotnet test
```

---

## API Endpoints

### Plans

- `GET /api/plans` — list all active plans

### Customers

- `POST /api/customers` — create a customer
```json
{ "name": "Jane Doe", "email": "jane@example.com" }
```

### Subscriptions

- `POST /api/subscriptions` — create and activate a subscription
```json
{ "customerId": "...", "planId": "..." }
```
- `DELETE /api/subscriptions/{id}` — cancel a subscription

### Invoices

- `POST /api/invoices/{id}/pay` — pay an invoice
- `GET /api/customers/{customerId}/invoices` — get all invoices for a customer

---

## Predefined Plans

Four plans are seeded automatically on startup:

- Basic Monthly — $9.99/month
- Pro Monthly — $29.99/month
- Basic Yearly — $99.99/year
- Pro Yearly — $299.99/year

Call `GET /api/plans` to get the plan IDs needed when creating a subscription.

---

## Idempotent Requests

`POST /api/customers`, `POST /api/subscriptions`, and `POST /api/invoices/{id}/pay` support idempotency. Pass a client-generated UUID in the `Idempotency-Key` header — duplicate requests with the same key return the original response without re-executing the command.

```
Idempotency-Key: 3fa85f64-5717-4562-b3fc-2c963f66afa6
```

---

## Architecture

The solution follows **Clean Architecture** with four layers that have strict inward-only dependencies:

```
SubscriptionBilling.Domain          (innermost — no dependencies)
SubscriptionBilling.Application     (depends on Domain)
SubscriptionBilling.Infrastructure  (depends on Application + Domain)
SubscriptionBilling.API             (depends on Application + Infrastructure)
SubscriptionBilling.Tests           (depends on Domain only)
```

### Domain (DDD)

Each of the four aggregates owns its invariants and raises domain events — there is no anemic model:

- **Customer** — created with a validated `Email` value object
- **Plan** — holds the canonical `Price` (Money VO) and `BillingCycle`; can be deactivated to prevent new subscriptions
- **Subscription** — locks in the plan's price at creation time; transitions through `Active → Cancelled`
- **Invoice** — generated automatically on activation and each billing cycle; enforces "cannot pay twice"

Domain events raised: `CustomerCreated`, `SubscriptionActivated`, `SubscriptionCancelled`, `InvoiceGenerated`, `PaymentReceived`.

### CQRS

Commands and queries are separated using **MediatR**:

- Commands mutate state and go through the `IUnitOfWork`
- Queries read directly from the repository and return DTOs

### Persistence

**EF Core InMemory** is used for simplicity. Aggregate boundaries are respected — each aggregate has its own `DbSet` and repository. Value objects (`Money`, `Email`) are mapped with `OwnsOne`.

### Outbox Pattern

Domain events are serialized to an `OutboxMessage` table inside the same `SaveChangesAsync` transaction via a `SaveChangesInterceptor`. A Hangfire job (`OutboxProcessor`) polls the table every minute for undelivered messages.

The interceptor and transactional write are fully implemented. The processor currently marks messages as processed and logs them, but does not dispatch events to handlers — extending it would require a type registry and an `IPublisher` call. The infrastructure is in place as a foundation.

### Background Billing Job

`BillingCycleJob` runs hourly via **Hangfire**. It queries all active subscriptions whose `NextBillingDate` has passed, generates a new invoice for each, and advances their billing date.

### Idempotency

Handlers that mutate state accept an optional `IdempotencyKey`. Before executing, they check the `ProcessedCommands` table. If the key is already present, commands that return a resource replay the original result (same `201 Created` response); void commands are skipped. The idempotency record and result are written in the same `SaveChangesAsync` call as the domain changes, so the check and write are atomic.

---

## Design Decisions

**Price is locked at subscription creation**

When a subscription is created, the plan's price at that moment is copied directly onto the subscription. This means plan price changes never retroactively affect existing subscribers — each subscription is a contract at a fixed rate. It also means invoice generation never needs to look up the plan; the subscription already carries everything needed to bill.

**Idempotency stores the original result, not just a processed flag**

The `ProcessedCommands` table stores the actual result (e.g. the created resource ID) alongside the idempotency key, not just a boolean marker. This means a duplicate request gets back the exact same `201 Created` response with the original ID — which is what the HTTP idempotency contract actually requires. Storing only a flag would mean the client has no way to recover the resource ID from a retried request.

**Plans are treated as a domain aggregate**

Plans could have been simple seeded configuration, but modelling them as a proper aggregate with a repository means they can be deactivated at runtime to stop new subscriptions without a redeploy. It also keeps the pricing and billing cycle logic inside the domain boundary rather than scattered across application config.

**Outbox captures events but does not dispatch in-process**

Every domain event is serialized into `OutboxMessages` within the same `SaveChangesAsync` transaction, guaranteeing at-least-once delivery even if the process crashes mid-request. The processor job intentionally stops at logging rather than dispatching to MediatR handlers — completing that step requires a type registry to map the stored `EventType` string back to a concrete type, which would be the natural next thing to add when an actual consumer (e.g. sending an email on `PaymentReceived`) is needed.
