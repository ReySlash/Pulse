# Analytics specification

## Dashboard time ranges

The dashboard offers 24-hour, 7-day, and 30-day windows and refreshes every 60 seconds. Events are stored in UTC and displayed in browser local time.

The global overview shows one summary card per active project with current status, uptime, 5xx error rate, p95 duration, and recent exception count.

Active project cards are ordered with unhealthy or monitoring-unavailable projects first, followed by healthy projects alphabetically.

Card metrics always use the last 24 hours, regardless of the detailed dashboard range selected elsewhere.

Projects without telemetry show an `Awaiting telemetry` state with integration setup instructions instead of zero-valued charts.

When telemetry is stale, the dashboard keeps the last-known metrics, adds a `Data stale` indicator, and shows the last-updated time.

Telemetry is marked stale after five minutes without a successfully ingested event; availability status remains based on health probes and is displayed separately.

If a dashboard API request fails, Pulse keeps the last successful data, shows `Unable to refresh`, and retries at the next 60-second refresh.

The dashboard also provides a `Refresh now` control for immediate retry.

During the initial load, the dashboard shows skeleton placeholders for cards, charts, and lists.

Project detail pages default to the last 24 hours.

Project detail pages include Overview, Availability, Request Performance, and Exceptions sections.

Request Performance shows the top 10 route/method combinations by request count and paginates the remaining combinations. Each row displays method, route template, request count, 5xx error rate, and p95 duration.

Rows default to request count descending and can be sorted by request count, 5xx error rate, or p95 duration.

Exceptions shows the top 10 groups by count with exception type, normalized message, count, first-seen time, and last-seen time.

Opening a group shows the five most recent examples with timestamp, route, status code, redacted message, and redacted stack trace.

Archived projects are accessed through a separate navigation section and their historical dashboards are read-only.

## Request performance

Show request count, HTTP 5xx error rate, and p95 request duration, grouped by route template and method. HTTP 4xx responses do not count as request errors. Unmatched route paths use a fixed label. The p95 for each bucket is calculated from individual request durations rather than averaging smaller percentiles.

The 24-hour view uses one-minute buckets; 7-day and 30-day views use hourly buckets. Duration distributions must remain available in aggregates after raw event deletion so p95 trends continue beyond seven days.

## Exceptions and availability

Exceptions are grouped by a fingerprint based on exception type and normalized message, with counts and recent examples. Normalization removes UUIDs, numeric IDs, email addresses, URLs, timestamps, and request-specific tokens before grouping. If normalization removes the entire message or leaves it too generic, Pulse uses the fixed `normalized-message` placeholder. Exact pattern definitions remain open. Availability is shown as a percentage plus incident timeline. Availability percentage is based on successful probe time divided by eligible scheduled probe time, excluding `monitoring_gap` results; each eligible probe is weighted equally. Incidents open after three consecutive failed/unhealthy probes and resolve after one success.

If a selected period contains no eligible probe results, the dashboard shows `Availability unavailable` and displays the monitoring-gap interval instead of a percentage.

During an active monitoring gap, the current project status is `Monitoring unavailable` rather than healthy or unhealthy.

When probing resumes, the dashboard uses the first eligible probe result to restore the current status while preserving the three-consecutive-failure incident threshold.

Incidents are dashboard-only; no alerts or manual acknowledge/resolve actions are in scope.

## Open analytics details

Exact time-window boundary rules, partial-bucket handling, aggregation query behavior, confidence and sample-size display for p95, exception fingerprinting, and archived-project navigation remain open.
