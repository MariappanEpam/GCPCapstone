# Basic Architecture Design

## Context

The system provides customer ticket booking and authorized theatre event management. The design favors managed GCP services, stateless application instances, transactional seat allocation, and a clear boundary around external payment processing.

## Logical architecture

```mermaid
flowchart LR
    Customer[Customer browser] --> CDN[Cloud CDN / HTTPS Load Balancer]
    Staff[Theatre staff browser] --> CDN
    CDN --> Web[React web application]
    Web --> Gateway[API Gateway]
    Gateway --> Api[ASP.NET Core API on Cloud Run]
    Api --> Identity[Identity provider]
    Api --> Sql[(Cloud SQL PostgreSQL)]
    Api --> Cache[Memorystore Redis]
    Api --> Queue[Pub/Sub]
    Api --> Payment[External payment provider]
    Queue --> Worker[Cloud Run worker]
    Worker --> Notify[Notification provider]
    Api --> Storage[Cloud Storage]
    Api --> Audit[Cloud Logging / Audit Logs]
    Api --> Secrets[Secret Manager]
    Api --> Monitor[Cloud Monitoring / Trace]
```

## Responsibilities

- React: event discovery, seat selection, checkout state, booking history, and staff management screens.
- Reporting: the booking store provides read-only aggregations for date, auditorium, department, monthly utilization, and cancellation trends; the staff API exposes them behind the theatre-manager boundary and React renders the tabular results.
- API Gateway: public API entry point, routing, quotas, and centralized API policy.
- ASP.NET Core API on Cloud Run: authorization, event management, booking workflow, payment orchestration, and validation.
- Cloud SQL for PostgreSQL: authoritative event, venue, seat, booking, payment-attempt, and audit-reference data.
- Memorystore Redis: short-lived availability/cache data only; never the source of truth for seat ownership.
- Pub/Sub and a Cloud Run worker: asynchronous notifications and retryable non-critical work.
- External payment provider: payment authorization, capture, refund, and payment webhooks.
- Cloud Storage: versioned static assets or generated booking artifacts where required.
- Secret Manager: payment, notification, and integration secrets.
- Cloud Logging, Monitoring, and Trace: structured operational telemetry and alerting.

## Booking transaction

1. Authenticate the customer and validate the event is bookable.
2. Start a database transaction and lock the requested event-seat rows, or use an equivalent serializable allocation strategy.
3. Reject unavailable seats; otherwise create an expiring hold with an idempotency key.
4. Initiate payment without storing card data.
5. On a verified, idempotent payment callback, transactionally convert the hold to confirmed and publish a notification event.
6. On expiry or payment failure, release the hold and make inventory available again.

The database constraint and transaction are the final protection against double booking. Cache responses must never authorize a sale.

## Security design

- Use an OIDC-compatible identity provider and short-lived access tokens.
- Enforce customer, theatre-manager, and platform-admin roles in the API, with theatre-level tenancy checks.
- Use separate Cloud Run service accounts for API and worker workloads.
- Grant each service only the required SQL, Pub/Sub, Secret Manager, Storage, and telemetry permissions.
- Keep payment data outside the platform; verify webhook signatures and reject replayed event IDs.
- Encrypt data in transit and at rest using managed encryption; assess customer-managed keys if required by policy.
- Apply API quotas, request validation, dependency timeouts, and structured security logging.

## Deployment and operations

- Use separate GCP projects or equivalent isolated environments for development, test, staging, and production.
- Build immutable container images in CI, scan them, and deploy to Cloud Run through an approved pipeline.
- Manage GCP resources through version-controlled infrastructure as code.
- Use database migrations as an explicit release step with backward-compatible schema changes.
- Configure Cloud SQL automated backups, point-in-time recovery where available, and a tested restore runbook.
- Define dashboards and alerts for API availability, p95 latency, 5xx rate, payment failures, Pub/Sub backlog, database saturation, and booking conflicts.
- Use gradual rollout and rollback to the previous known-good Cloud Run revision.

## Open architecture decisions

- Identity provider and role provisioning model
- Payment and notification providers
- Cloud SQL sizing, regional topology, and high-availability tier
- Exact peak-load target and autoscaling limits
- Seat-map versioning and venue tenancy model
- Required RPO/RTO and data residency
