# Module boundaries

The backend is an approved ASP.NET Core modular monolith, organized around product responsibilities. Exact project and assembly boundaries remain open.

Candidate responsibilities derived from approved behavior:

- **Identity and access:** owner authentication and session handling; ingestion key lifecycle.
- **Projects:** monitored application registration, health URL editing, and archival.
- **Ingestion:** request/exception validation, deduplication, and accepted/duplicate results.
- **Availability:** probe scheduling/results and incident state transitions.
- **Analytics:** dashboard time ranges and request, exception, and availability summaries.
- **Retention:** deletion of raw events after seven days and long-term aggregate preservation.

These responsibilities are a planning outline, not a settled dependency graph. Keep boundaries proportionate to a single deployable backend and do not add generic abstractions without a demonstrated need.
