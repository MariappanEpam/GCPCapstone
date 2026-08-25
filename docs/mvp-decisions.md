# MVP decisions

The local default uses `InMemoryBookingStore` to make the vertical slice immediately runnable. It implements expiry, idempotency, and process-local locking behind `IBookingStore`; it is not suitable for multiple API instances or durable bookings.

The payment operation is intentionally absent. A successful booking confirmation must be replaced by a verified provider callback before production. The `X-Role` header is a local authorization seam only and must be replaced with validated OIDC claims. These are explicit release blockers, not security or payment simulations.
