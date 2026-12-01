# Problem statement

The owner maintains several applications that are deployed independently and may use different providers and technology stacks. Operational information is scattered across dashboards and logs, and the owner often checks systems only after a failure occurs.

This fragmentation makes it harder to see whether production applications are reachable, whether server failures are recurring, and which endpoints have degraded in performance. Pulse will collect a deliberately narrow set of signals from applications and health probes, then present a shared operational overview.

## Initial validation boundary

The first real integration is Kinetiq production. The MVP will collect request and exception events from its NestJS backend and probe a dedicated production health endpoint. Database and infrastructure metrics, browser analytics, general logs, and business events are outside the initial scope.

The product is initially for personal use. Public distribution, multi-user collaboration, and commercial requirements have not been established.
