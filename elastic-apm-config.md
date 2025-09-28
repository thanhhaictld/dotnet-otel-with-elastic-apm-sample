# Elastic APM Configuration for Fire Job Background Worker

## Diagram
```mermaid
graph LR
DOTNET_BACKGROUND_WORKER -->|OTLP| OtelCollector -->|OTLP| ElasticAPMServer --> Kibana[Frontend Query Kibana]

```

## Environment Variables for OTLP to Elastic APM

To properly send OpenTelemetry data to Elastic APM and have the transaction type show as "job" instead of "unknown", set these environment variables:

### Required Environment Variables

```bash
# Elastic APM Server OTLP endpoint
OTEL_EXPORTER_OTLP_ENDPOINT=https://your-elastic-apm-server:8200

# Elastic APM authentication
OTEL_EXPORTER_OTLP_HEADERS=Authorization=Bearer your-secret-token

# Service information
OTEL_SERVICE_NAME=ObservabilityDemo
OTEL_SERVICE_VERSION=1.0.0
OTEL_SERVICE_NAMESPACE=fire-department

# Resource attributes that help Elastic APM categorize transactions
OTEL_RESOURCE_ATTRIBUTES=service.name=ObservabilityDemo,service.version=1.0.0,deployment.environment=development
```

### Docker Compose Configuration

If you're using Docker Compose with Elastic Stack, add these environment variables to your service:

```yaml
environment:
  - OTEL_EXPORTER_OTLP_ENDPOINT=http://apm-server:8200
  - OTEL_EXPORTER_OTLP_HEADERS=Authorization=Bearer your-secret-token
  - OTEL_SERVICE_NAME=ObservabilityDemo
  - OTEL_SERVICE_VERSION=1.0.0
  - OTEL_RESOURCE_ATTRIBUTES=service.name=ObservabilityDemo,service.version=1.0.0,deployment.environment=development
```

## Troubleshooting Transaction Types

The updated code now uses:
- `transaction.name`: `fire-job-{jobType}` (alert, notification, evacuation, inspection)
- `transaction.type`: `job`
- `service.framework.name`: `background-worker`
- `span.kind`: `internal`

These attributes should help Elastic APM properly categorize the background worker transactions as "job" type transactions.