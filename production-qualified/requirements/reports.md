# FR-014: Reports

## Jira source

`ETSTCC-13003`, "Generate booking / utilization / cancellation reports with required breakdowns".

## Confirmed behavior

- A theatre manager can request booking reports grouped by date, auditorium, or department.
- A theatre manager can request utilization reports containing monthly usage, capacity, and occupancy percentage.
- A theatre manager can request cancellation reports containing monthly cancellation counts.
- Report endpoints reject callers without the theatre-manager role.

## MVP decisions and limits

- Reports are on-screen JSON/table data; file export is not specified by Jira and is deferred.
- Occupancy percentage is claimed seats divided by scheduled event capacity, expressed as a percentage.
- Department is an optional booking input. Missing department data is reported as `Unassigned`.
- Cancellation rows remain empty until the cancellation workflow is implemented; the report contract is ready for that data.

## Verification

The report store tests cover date and department grouping, utilization arithmetic, and invalid grouping. API authorization and browser acceptance remain release checks for a production persistence and identity implementation.