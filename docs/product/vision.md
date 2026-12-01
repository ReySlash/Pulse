# Pulse product vision

Pulse is a private, single-user operations dashboard for the independently deployed applications maintained by its owner. It will bring production availability, request performance, and exceptions into one place so the owner can notice and investigate problems without checking several provider dashboards after something breaks.

The first release will prove this value with Kinetiq. It will favor a small, dependable operational view that can run on existing infrastructure and remain useful to one developer.

## Audience

- **Primary user:** the owner and maintainer of Pulse and the monitored applications.
- **Initial monitored application:** Kinetiq, instrumented at its NestJS backend.
- **Future audience:** additional applications owned by the same user. External customers, teams, and public registration are not MVP requirements.

## Success direction

The MVP is useful when the owner can sign in and see Kinetiq production availability, recent incidents, request volume, server error rate, p95 request duration, and grouped exceptions in a regularly refreshed dashboard.

Specific measurable release criteria remain in [acceptance criteria](../quality/acceptance-criteria.md).
