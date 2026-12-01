# AI and MCP specification

## Release decision

AI capabilities are deferred until after the MVP. The first release should establish trusted operational telemetry and deterministic dashboard metrics before exposing data to AI tools.

## Future direction

Read-only MCP tools for project health, endpoint metrics, errors, and incidents are a candidate future capability. No assistant, model provider, MCP transport, RAG store, tool contract, or authorization model has been approved. AI must not run arbitrary SQL or modify monitored production systems; these remain guiding constraints from initial product requirements.
