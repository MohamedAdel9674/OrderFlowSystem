OrderFlow

A .NET 9 order-processing API built with Clean Architecture.
Instrumented with OpenTelemetry, scraped by Prometheus, and visualized in Grafana.

<hr>

Technologies

.NET 9 · C# · OpenTelemetry · Prometheus · Grafana · SQL Server · Redis · Docker · MediatR · FluentValidation · EF Core

<hr>

Observability Architecture

Handlers and the background worker emit spans and metrics through DiagnosticsConfig.
OpenTelemetry picks those up in the API layer via AddCustomMetricsAndTracing, exports traces to the console, and exposes metrics at /metrics.
Prometheus scrapes that endpoint every 5 seconds (prometheus.yml → host.docker.internal:7121).
Grafana reads Prometheus and shows dashboards plus alerts for pending orders and high error rate.

Flow: Application code → OpenTelemetry → /metrics → Prometheus → Grafana

<hr>

Implementation Highlights

Clean Architecture keeps Domain free of telemetry. Application owns DiagnosticsConfig using only System.Diagnostics, so handlers never depend on OpenTelemetry packages. Infrastructure runs EF Core, Redis, health checks, and the order-processing worker. The API wires exporters and endpoints.

The Extensions folder keeps Program.cs thin. AddCustomMetricsAndTracing registers tracing and metrics. AddCustomSwagger handles OpenAPI.

DiagnosticsConfig defines OrderFlow.Tracer, OrderFlow.Meter, orders.created.count, orders.pending.count, and worker.activity.count. Creating an order starts a CreateOrder span and increments created/pending counters. The background worker later decreases pending count and records worker activity.

Health checks for SQL Server and Redis are exposed at /health as JSON with per-dependency status.

<hr>

Screenshots

Grafana Dashboard — panels for orders created, pending volume, and worker activity.

<img src="Images/GrafanaDashboard.png" alt="Grafana Dashboard" width="900" />

Traces — request and handler spans from the OpenTelemetry pipeline.

<img src="Images/Tracing.png" alt="Traces" width="900" />

Application Logs — structured logs from order creation and the background worker.

<img src="Images/Logging.png" alt="Application Logs" width="900" />

Health Checks — healthy stack vs dependency failure after stopping Redis.

<img src="Images/Healthy.png" alt="Healthy" width="900" />

<img src="Images/Unhealthy.png" alt="Unhealthy" width="900" />

Alerts — pending orders alert and high error rate alert in Grafana.

<img src="Images/OrderPendingAlert.png" alt="Order Pending Alert" width="900" />

<img src="Images/HighErrorRateAlert.png" alt="High Error Rate Alert" width="900" />

<hr>

Testing Scenarios

Normal flow: start SQL Server, Redis, and the API on HTTPS port 7121. Run docker compose up -d for Prometheus and Grafana. Create and query orders through Swagger. Check console traces, /metrics, Grafana panels, and /health reporting Healthy.

Dependency failure: stop SQL Server while the API is running. Call /health and expect Unhealthy for SQL Server. Retry order operations to see errors in logs and to validate the high error rate alert. Restart SQL Server and confirm /health returns Healthy again.

<hr>

Quick Start

docker compose up -d

dotnet run --project OrderFlow.Api

Useful URLs: https://localhost:7121/swagger · https://localhost:7121/metrics · https://localhost:7121/health · http://localhost:9090 · http://localhost:3000
