# Deployment architecture

## MVP target

- Use the owner’s existing VPS, targeting $0/month incremental spend.
- Run the ASP.NET Core backend and PostgreSQL using Docker Compose.
- Serve the React/Vite dashboard as a separate static client; exact hosting arrangement remains open.
- Put a reverse proxy in front of Pulse and enable automatic TLS certificates.
- Maintain a staging deployment of Pulse for testing changes. Monitored applications contribute production data only.
- Do not send Pulse self-telemetry in the MVP.
- Automated backups are excluded; data can be lost if the VPS or disk fails.

## Operational details still open

VPS capacity, domain/DNS, proxy product, container update and rollback flow, secret injection, firewall policy, PostgreSQL volume and maintenance, backup decision after MVP, migrations during deployment, resource monitoring, and restore objectives require discovery. The $0 target depends on existing infrastructure and is not independently verified.
