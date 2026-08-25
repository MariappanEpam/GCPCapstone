# Jira Intake: ETSTCC-13002

## Confirmed Jira facts

| Field | Value |
| --- | --- |
| Key | ETSTCC-13002 |
| Summary | [Capstone project-GCP-Mariappan Ganesan]Ticket booking system and event manager for Play theatres |
| Type | Story |
| Status | Open |
| Priority | Minor |
| Assignee | Unassigned |
| Reporter | Mariappan Ganesan |
| Description | Empty |
| Acceptance criteria | Not provided |
| Comments, links, attachments, subtasks | None returned |

## Interpreted scope

The title indicates two related capabilities:

1. Customers discover theatre events and book available seats.
2. Authorized theatre staff manage events, schedules, venues, seating, capacity, and bookings.

These capabilities are treated as the working scope, not as confirmed acceptance criteria.

## Assumptions used by the baseline

- A booking reserves one or more seats for a scheduled event.
- A seat must not be sold twice for the same event.
- Customers can view booking confirmation and cancellation status.
- Theatre staff have a separate privileged management workflow.
- The system is initially deployed in one agreed GCP region.
- Payment processing is delegated to an external PCI-compliant provider; card data is not stored by this system.

## Decisions required

- Supported theatres, countries, currencies, tax rules, and time zones
- Customer sign-in method and whether guest checkout is allowed
- Payment provider, payment timeout, refund policy, and reconciliation process
- Seat map model: fixed venue layouts, general admission, or both
- Booking hold duration and cancellation cutoff
- Notification channels and message templates
- Expected peak concurrent users and booking transactions
- Availability objective, recovery point objective, and recovery time objective
- Personal-data retention, deletion, and regulatory requirements
