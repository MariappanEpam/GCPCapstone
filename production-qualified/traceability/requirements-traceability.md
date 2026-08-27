# Requirements Traceability

| Requirement group | Primary component | Evidence required |
| --- | --- | --- |
| FR-001 to FR-003 | React, API, Cloud SQL read model | UI acceptance, API contract, browser tests |
| FR-004 to FR-005 | Booking service, Cloud SQL transaction and constraints | Hold-expiry and concurrent-booking tests |
| FR-006 to FR-010 | Payment adapter, booking service, Pub/Sub worker | Payment-provider sandbox and idempotency tests |
| FR-011 to FR-013 | Event-management API, React staff workflow | Role-based API and UI acceptance tests |
| FR-014 Reports (ETSTCC-13003) | Booking store aggregation, staff report API, React Reports panel | `BookingTests` report unit tests, API authorization test, browser report acceptance |
| FR-014 to FR-015 | Identity integration, authorization middleware, audit sink | Authorization, audit completeness, and negative tests |
| FR-016 to FR-017 | Notification worker, Cloud Run probes | Integration and deployment smoke tests |
| NFR-001 to NFR-005 | Cloud Run, API Gateway, Cloud SQL, Redis | Load test, SLO dashboard, concurrency evidence |
| NFR-006 to NFR-010 | IAM, Secret Manager, Cloud SQL, Logging | Threat model, scans, privacy review, restore drill |
| NFR-011 to NFR-012 | Logging, Monitoring, Trace, Pub/Sub, payment adapter | Fault injection and operational readiness tests |
| NFR-013 to NFR-016 | React, CI/CD, infrastructure as code | Accessibility, browser, pipeline, and review evidence |

## Requirement lifecycle

`Proposed` -> `Product confirmed` -> `Implemented` -> `Verified` -> `Production accepted`

Current state for this package: all requirements are `Proposed` because Jira did not contain acceptance criteria. Product confirmation is the first release gate.
