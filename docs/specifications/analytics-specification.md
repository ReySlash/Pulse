# Analytics specification

## Dashboard time ranges

The dashboard offers 24-hour, 7-day, and 30-day windows and refreshes every 60 seconds. Events are stored in UTC and displayed in browser local time.

## Request performance

Show request count, HTTP 5xx error rate, and p95 request duration, grouped by route template and method. HTTP 4xx responses do not count as request errors. Unmatched route paths use a fixed label. The p95 for each bucket is calculated from individual request durations rather than averaging smaller percentiles.

The 24-hour view uses one-minute buckets; 7-day and 30-day views use hourly buckets. Duration distributions must remain available in aggregates after raw event deletion so p95 trends continue beyond seven days.

## Exceptions and availability

Exceptions are grouped by fingerprint with counts and recent examples. Availability is shown as a percentage plus incident timeline. Availability percentage is based on successful probe time divided by total scheduled probe time, with each probe weighted equally. Incidents open after three consecutive failed/unhealthy probes and resolve after one success.

Incidents are dashboard-only; no alerts or manual acknowledge/resolve actions are in scope.

## Open analytics details

Exact time-window boundary rules, partial-bucket handling, aggregation query behavior, confidence and sample-size display for p95, exception fingerprinting, and archived-project navigation remain open.
