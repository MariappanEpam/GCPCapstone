# Non-Functional Requirements

Targets are proposed engineering baselines and require confirmation against expected traffic and business priorities.

| ID | Area | Requirement | Verification |
| --- | --- | --- | --- |
| NFR-001 | Availability | Booking and event-read APIs shall target 99.9% monthly availability, excluding approved maintenance. | SLO monitoring |
| NFR-002 | Performance | P95 event browsing and availability reads shall complete within 500 ms under agreed peak load. | Load test |
| NFR-003 | Performance | P95 booking command response shall complete within 2 seconds, excluding external payment completion time. | Load and integration test |
| NFR-004 | Consistency | Seat allocation shall use transactional concurrency control and demonstrate zero double-booking in stress tests. | Concurrency test |
| NFR-005 | Scalability | Stateless API instances shall scale horizontally without session affinity. | Autoscaling test |
| NFR-006 | Security | All external traffic shall use TLS; service-to-service calls shall use authenticated identity and least-privilege IAM. | Security review and scan |
| NFR-007 | Security | Secrets and payment-provider credentials shall be stored in Secret Manager and never logged or committed. | Configuration scan |
| NFR-008 | Privacy | Logs shall exclude payment credentials and unnecessary personal data; retention and deletion shall follow the approved policy. | Log inspection and privacy review |
| NFR-009 | Auditability | Security-sensitive and business state changes shall include actor, action, entity, timestamp, and correlation ID. | Audit record test |
| NFR-010 | Recovery | Database backups shall be automated and restore procedures tested at least before production release and quarterly thereafter. | Restore drill |
| NFR-011 | Observability | Services shall emit structured logs, metrics, traces or correlation IDs, and alerts for error rate, latency, saturation, and booking failures. | Operational readiness test |
| NFR-012 | Resilience | Transient dependency failures shall use bounded timeouts, retries with backoff, and idempotency; payment callbacks shall be replay-safe. | Fault-injection test |
| NFR-013 | Accessibility | Customer and staff web workflows shall meet WCAG 2.1 AA for the supported browser set. | Automated and manual accessibility test |
| NFR-014 | Compatibility | The web client shall support the browser matrix selected by product and QA. | Browser test matrix |
| NFR-015 | Maintainability | API contracts, database migrations, infrastructure, and operational runbooks shall be version-controlled and reviewed. | Repository and review checklist |
| NFR-016 | Delivery | Pull requests shall pass build, unit, integration, security, and deployment smoke checks before release. | CI pipeline evidence |
