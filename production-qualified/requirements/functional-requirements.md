# Functional Requirements

Priority uses MoSCoW: Must, Should, Could, or Won't for this baseline. All requirements are pending product-owner confirmation because Jira supplied no acceptance criteria.

| ID | Priority | Requirement | Verification |
| --- | --- | --- | --- |
| FR-001 | Must | Customers shall browse theatres, events, dates, times, and availability. | API and UI acceptance test |
| FR-002 | Must | Customers shall view event details including venue, start time, duration, pricing, and available capacity. | API contract test |
| FR-003 | Must | Customers shall select available seats or capacity units for a scheduled event. | UI and API integration test |
| FR-004 | Must | The system shall create a temporary booking hold with an expiry time before payment is finalized. | Integration test with clock control |
| FR-005 | Must | The system shall prevent two successful bookings from claiming the same seat or capacity unit. | Concurrent booking test |
| FR-006 | Must | Customers shall submit payment through the configured external payment provider. | Provider sandbox test |
| FR-007 | Must | The system shall make a booking final only after verified payment success. | Payment webhook integration test |
| FR-008 | Must | Customers shall receive a unique booking reference and view booking status. | End-to-end test |
| FR-009 | Should | Customers shall cancel eligible bookings according to the configured cancellation policy. | Policy boundary tests |
| FR-010 | Should | The system shall issue refund requests for eligible cancellations through the payment provider. | Provider sandbox test |
| FR-011 | Must | Authorized theatre staff shall create, update, publish, unpublish, and cancel events. | Role-based API test |
| FR-012 | Must | Authorized theatre staff shall configure venues, schedules, prices, seating, and capacity. | Role-based API test |
| FR-013 | Must | Staff shall view bookings and occupancy for an event. | API and UI acceptance test |
| FR-014 | Must | The system shall enforce role-based access for customer and staff operations. | Authorization test suite |
| FR-015 | Must | The system shall record an audit event for event, seating, pricing, booking, cancellation, and refund state changes. | Audit integration test |
| FR-016 | Should | The system shall send booking and cancellation notifications using configured channels. | Notification integration test |
| FR-017 | Must | The system shall expose health and readiness endpoints for deployment and monitoring. | Deployment smoke test |

## Business invariants

- A confirmed booking references exactly one event and a unique booking reference.
- A seat or capacity unit can have at most one active confirmed booking for an event.
- A cancelled or expired hold cannot be completed without a new availability check.
- Payment callbacks are idempotent and cannot create duplicate bookings.
- Staff actions are denied unless the authenticated user has the required theatre-management role.
