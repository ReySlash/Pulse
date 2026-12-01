# User workflows

## Review production health

1. The owner signs in to Pulse using the provisioned account.
2. The dashboard shows Kinetiq production health, current or recent availability incidents, request count, 5xx error rate, p95 duration, and exception groups.
3. The owner selects a 24-hour, 7-day, or 30-day range. The dashboard refreshes every 60 seconds and displays timestamps in the browser’s local timezone.
4. The owner opens an exception group to inspect its count and recent detailed examples.

Detailed exception navigation and exact dashboard interactions remain open.

## Register or update Kinetiq

The owner registers Kinetiq production, enters its public HTTPS health URL, and creates a production ingestion key. The URL can later be edited without losing project identity or telemetry history. A leaked key can be revoked and replaced.

## Investigate an availability incident

Pulse probes the configured health URL every 60 seconds with a two-second timeout. It opens an incident after three consecutive failed or unhealthy probes and resolves it after one successful probe. Incidents appear in the dashboard; no outbound notifications or manual incident controls are included in the MVP.

## Archive an application

Archiving stops new telemetry collection and health probes. Historical dashboards remain read-only. Raw events still expire after seven days; aggregates and availability history remain indefinitely.
