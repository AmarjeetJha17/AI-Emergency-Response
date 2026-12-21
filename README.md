# AI Emergency Response

**A full-stack incident-management and coordination platform built with C# and .NET 10.**

[![CI](https://github.com/AmarjeetJha17/AI-Emergency-Response/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/AmarjeetJha17/AI-Emergency-Response/actions/workflows/ci.yml)
[![CodeQL](https://github.com/AmarjeetJha17/AI-Emergency-Response/actions/workflows/codeql.yml/badge.svg?branch=master)](https://github.com/AmarjeetJha17/AI-Emergency-Response/actions/workflows/codeql.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

AI Emergency Response explores how software can help operational teams report incidents, monitor changing situations, coordinate resources, and use AI-assisted analysis while keeping people responsible for decisions. It is an engineering and portfolio project, not a production emergency-dispatch system.

[Portfolio showcase](https://blooming-spire-13305-68de123a1cb9.herokuapp.com/) · [YouTube walkthrough](https://youtu.be/MRcmSNi9vns) · [Source repository](https://github.com/AmarjeetJha17/AI-Emergency-Response)

The hosted portfolio URL is a static project tour with screenshots. It is separate from the full Web/API application described below. Do not use this software to report, manage, or coordinate real emergencies.

## Project objectives

- Keep incident reports, status history, location, evidence, and operational notes together.
- Give operators geographic and dashboard views of incidents and resources.
- Model assignments, escalations, notifications, and grouped operational situations.
- Add AI-supported extraction, retrieval, and recommendations with review and policy controls.
- Make service boundaries, configuration, tests, and deployment infrastructure visible to developers.

## Features

### Incident management

- ASP.NET Core API endpoints and MVC pages support incident reporting, filtering, detail review, status changes, locations, media metadata, and history.
- Deterministic rules calculate severity and priority scores with recorded reasons.
- Duplicate detection can combine text embeddings with time, location, and incident type. Candidate matches require review before relationships are confirmed.
- Image and video evidence workflows include validation and visual-review components. Video frame extraction depends on external runtime tools that are not included in the API image.

### Coordination and operational context

- Dashboards and Leaflet maps show incident and resource information.
- Resources have status, location, assignments, history, and row-version concurrency protection. Assignment is an application workflow; it does not contact or dispatch real responders.
- Operators can acknowledge or resolve escalations and review operational situations formed from related incidents.
- Notifications are persisted. SignalR publishes update hints; clients refresh API snapshots after reconnect rather than treating hub messages as a durable event log.

### AI, knowledge, and predictive components

- Optional Azure OpenAI chat and embedding clients support structured incident analysis, duplicate matching, visual analysis, and Copilot flows.
- Knowledge documents can be parsed, chunked, embedded, and retrieved through Azure AI Search when those services are configured.
- Copilot includes citations, grounding checks, conversation memory, feedback, and read-only query tools.
- Controlled Copilot actions are stored as proposals with approval, expiry, policy revalidation, and audit metadata. The implemented executable note/tag actions do not dispatch resources.
- ML.NET code includes escalation-risk, forecasting, resource-demand, and hotspot components. Model quality and operational predictive accuracy are not established by the presence of these components.

AI is configurable and requires provider configuration when enabled. The hosted showcase is static and makes no live AI claim. Treat any AI output in a configured application environment as advisory and verify it independently.

## Screenshots

These are genuine repository screenshots from a local portfolio verification session. They show selected screens, not a complete or current end-to-end acceptance run.

| Dashboard | Incident queue |
|---|---|
| ![Dashboard with incident counts and operational status](docs/portfolio/screenshots/dashboard-2026-10-18.png) | ![Incident review queue](docs/portfolio/screenshots/incident-queue-2026-10-18.png) |

| Map | Resource command center |
|---|---|
| ![Operational map with incident and resource context](docs/portfolio/screenshots/live-map-overview-2026-10-18.png) | ![Resource command center in a loading state](docs/portfolio/screenshots/resource-command-center-loading-2026-10-18.png) |

| Situation center | Copilot question form |
|---|---|
| ![Situation center screenshot](docs/portfolio/screenshots/situation-command-center-2026-10-18.png) | ![Copilot question form without a claimed response](docs/portfolio/screenshots/copilot-question-form-2026-10-18.png) |

The resource screenshot is visibly in a loading state. The Copilot screenshot documents the question form; it is not evidence of a generated answer. More images and their evidence notes are indexed in [portfolio screenshots](docs/portfolio/screenshots/README.md).

## Architecture

The repository uses a **layered application architecture** split across Domain, Application, Infrastructure, API, and MVC Web projects. The API and Web are separate ASP.NET Core processes; this is not a set of independently deployed domain microservices. Infrastructure contains EF Core persistence and integrations. Some selected work is sent through Azure Service Bus when configured; several background queues remain process-local and run in the API process.

```mermaid
flowchart LR
    Browser[Browser: Razor UI and JavaScript] --> Web[ASP.NET Core MVC Web]
    Browser -. SignalR connection .-> API[ASP.NET Core Web API]
    Web -->|HTTP API clients| API
    API --> App[Application layer]
    App --> Domain[Domain model and rules]
    App --> Infra[Infrastructure services]
    Infra --> SQL[(SQL Server 2025)]
    API --> Blob[(Optional Azure Blob Storage)]
    API --> Search[(Optional Azure AI Search)]
    API --> AI[Optional Azure OpenAI]
    API -. selected durable jobs when configured .-> Bus[Azure Service Bus]
    Web -. shared Data Protection keys when configured .-> Blob
```

```mermaid
sequenceDiagram
    actor Reporter
    participant Web as MVC Web
    participant API as Web API
    participant Rules as Application/domain rules
    participant DB as SQL Server
    Reporter->>Web: Submit incident report
    Web->>API: Authenticated API request
    API->>Rules: Validate and calculate severity/priority
    Rules-->>API: Scores and reasons
    API->>DB: Save incident and status history
    DB-->>API: Persisted incident
    API-->>Web: Incident response
    Web-->>Reporter: Show confirmation and review state
```

```mermaid
flowchart TD
    Incident[Incident or document input] --> Checks[Input validation and security checks]
    Checks --> Queue[Configured processing queue]
    Queue --> Provider[Optional AI provider]
    Provider --> Result[Analysis or recommendation]
    Result --> Policy[Review and policy checks]
    Policy --> Human[Authorized human reviews]
    Human -->|approve permitted proposal| Action[Allowed note/tag action]
    Human -->|reject or defer| Record[Persist decision and audit metadata]
    Action --> Record
```

The AI diagram describes the controlled proposal path. Not every AI result becomes an executable action; many results are stored for review. Queue durability varies by job type.

### Technology stack

| Area | Technologies used in the repository |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core MVC, ASP.NET Core Web API |
| Application/data | Layered Domain and Application projects, EF Core, SQL Server 2025 |
| UI | Razor, JavaScript, Bootstrap, Leaflet, Syncfusion components |
| AI/ML | Azure OpenAI via `Microsoft.Extensions.AI`, Azure AI Search integration, ML.NET |
| Realtime | ASP.NET Core SignalR |
| Infrastructure | Docker, Azure Bicep, Azure Container Apps, Azure SQL, Blob Storage; optional Service Bus/Search/Key Vault |
| Quality | xUnit, Moq, Coverlet, SQL integration tests, offline Copilot evaluation, load-test project, CI, CodeQL, dependency review |

## Data model

`ApplicationDbContext` extends ASP.NET Core Identity's EF Core context. The model includes:

- Incidents, types, departments, locations, media references, notes, tags, duplicate candidates/relations, and status history.
- Resources, assignments, and resource status history. Resources use a SQL Server row version as a concurrency token.
- Escalations, operational situations and their incident links, notifications, and audit records.
- AI analyses, visual analyses, knowledge documents/chunks, Copilot conversations/messages/feedback/action proposals, outbox messages, and background-job execution records.

Incident embeddings are mapped to SQL Server's native `vector(1536)` type and used by the duplicate-detection implementation when embedding services are enabled. The schema contains additional AI and operational entities; this does not imply each service is configured or used in every deployment. See the EF configurations and migrations under `src/EmergencyResponse.Infrastructure/Persistence`.

## Authentication and authorization

The API uses ASP.NET Core Identity for user and role storage, issues JWTs, and applies role and permission policies to protected API actions. The MVC Web application uses an HTTP-only, secure cookie and calls the API through server-side typed HTTP clients; browser-side map/realtime integrations also connect to API endpoints.

Role/permission checks and security middleware exist in source, but their presence is not proof that every access path is correct. The repository's security and feature-verification notes record gaps that must be resolved before any real operational use. Do not treat the portfolio showcase as an authenticated application; it has no login or API access.

## Local development

### Prerequisites

- .NET 10 SDK.
- SQL Server 2025 for the full application schema, including native vector columns.
- A Syncfusion license key for normal Web application startup.
- An HTTPS development certificate for the checked-in launch profiles.
- Azure OpenAI credentials and chat/embedding deployments if AI remains enabled. AI can be disabled for non-AI development with `AI:Enabled=false`; the corresponding services return disabled implementations.
- Azure AI Search, Azure Storage, or Service Bus only for workflows that use those integrations.

Restore the repository-local EF tool and build the solution:

```powershell
dotnet tool restore
dotnet restore AI-Emergency-Response.slnx
dotnet build AI-Emergency-Response.slnx --configuration Release
dotnet dev-certs https --trust
```

### Configure local secrets

The API and Web projects have User Secrets IDs. Use User Secrets or environment variables for local values; do not put credentials in tracked JSON. For an isolated local SQL Server, configure at least:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your local SQL Server 2025 connection string>" --project src/EmergencyResponse.Api
dotnet user-secrets set "Jwt:SecretKey" "<random signing key of at least 32 characters>" --project src/EmergencyResponse.Api
dotnet user-secrets set "Syncfusion:LicenseKey" "<your Syncfusion license key>" --project src/EmergencyResponse.Web
```

If AI is enabled, provide `AI:Endpoint`, `AI:Deployment`, and `AI:EmbeddingDeployment`, plus either `AI:ApiKey` or an Azure Identity credential with permission to use the configured endpoint. For a local run without a provider, set:

```powershell
dotnet user-secrets set "AI:Enabled" "false" --project src/EmergencyResponse.Api
```

The Web project's `ApiSettings:BaseUrl` defaults to the API HTTPS launch URL. Override it if you use a different endpoint. Environment variables use double underscores, for example `ConnectionStrings__DefaultConnection` and `AI__Enabled`.

### Apply migrations and run

Review the target server/database and pending migration operations before applying schema changes. The explicit EF command is:

```powershell
$env:ConnectionStrings__DefaultConnection = "<same local SQL connection string>"
dotnet ef database update `
  --project src/EmergencyResponse.Infrastructure `
  --startup-project src/EmergencyResponse.Api `
  --context ApplicationDbContext
```

The EF design-time context reads `ConnectionStrings__DefaultConnection` from the process environment, not API User Secrets. Set that variable in the current shell to the intended database connection before running EF; do not print or commit its value.

Development and Test API startup also applies pending migrations before seeding reference data, roles, and the configured admin account. This can modify the database selected by `ConnectionStrings:DefaultConnection` or `ConnectionStrings:TestDatabase`. Never point a Development/Test startup at a shared or production database. Production startup does not auto-migrate; use a reviewed release migration process.

Start the API and Web in separate terminals from the repository root:

```powershell
dotnet run --project src/EmergencyResponse.Api --configuration Release --launch-profile https
```

```powershell
dotnet run --project src/EmergencyResponse.Web --configuration Release --launch-profile https
```

The launch profiles use API `https://localhost:7191` and Web `https://localhost:7201`. The API exposes `/health/live` and `/health/ready`; readiness includes tagged dependency checks and is distinct from liveness.

### Create a migration

```powershell
dotnet ef migrations add <MigrationName> `
  --project src/EmergencyResponse.Infrastructure `
  --startup-project src/EmergencyResponse.Api `
  --context ApplicationDbContext
```

Review the generated migration and model snapshot before committing. The CI workflow checks for pending EF model changes.

## Docker and Azure

Build the existing Web and API images from the repository root:

```powershell
docker build -f docker/Dockerfile.web -t emergencyresponse-web:local .
docker build -f docker/Dockerfile.api -t emergencyresponse-api:local .
```

Both Dockerfiles publish the corresponding .NET 10 project, use the ASP.NET runtime image, expose container port 8080, and run as a non-root container user. They do not bake User Secrets into the images. Supply runtime configuration using the target platform's secret and environment-variable mechanism.

Azure infrastructure is defined in Bicep under `infra/`, including general environment templates and isolated portfolio-demo templates. Those templates cover resources such as Container Apps, Azure SQL, storage, networking, identities, and optional integrations. They are not a one-command production deployment recipe: review the parameters, identity permissions, private networking, secret inputs, migration procedure, and costs before using any template. See [deployment documentation](docs/deployment), [configuration reference](docs/deployment/configuration-reference.md), and [portfolio deployment notes](docs/deployment/cost-conscious-portfolio-demo.md).

The Railway PortfolioShowcase branch has separate instructions in [railway-showcase.md](docs/portfolio/railway-showcase.md). That showcase serves static portfolio content and does not deploy the API or database.

## Testing

Run unit tests:

```powershell
dotnet test tests/EmergencyResponse.UnitTests/EmergencyResponse.UnitTests.csproj --configuration Release
```

Integration tests require a disposable SQL Server database named `EmergencyResponse_IntegrationTests`; test configuration comes from `ConnectionStrings__TestDatabase`. Load tests use a separate disposable `ConnectionStrings__LoadTestDatabase`. Never aim test configuration at shared or production data. The test harness may reset its guarded databases.

The repository also contains offline Copilot evaluation fixtures and a load-test project. CI restores and builds the solution, checks EF model changes, runs unit and SQL integration tests, executes offline AI evaluation and a performance smoke workload, checks configured Domain/Application coverage, builds both container images, and compiles Bicep. CI green status does not establish live-provider quality, full end-to-end readiness, or operational capacity. See [test strategy](docs/testing/test-strategy.md), [AI evaluation](docs/testing/ai-evaluation.md), and the [GitHub Actions history](https://github.com/AmarjeetJha17/AI-Emergency-Response/actions).

## Known limitations and safety

- This project is not approved for real emergency operations and does not contact emergency authorities.
- Assigning a resource in the application does not dispatch a real responder.
- AI, embeddings, search, Azure Maps context, Blob Storage, and Service Bus depend on configuration and external permissions. They may be disabled or unavailable.
- Some job queues are in-memory and several retry/side-effect paths are not proven crash-safe or exactly-once.
- Model quality, AI accuracy, sustained production capacity, disaster recovery, and operational outcomes are not established here.
- Security, authorization, recovery, and integration concerns are documented in the [security notes](docs/security) and [feature verification register](docs/portfolio/feature-verification.md). Review those limits before extending or deploying the full application.
- Use fabricated incidents and synthetic media only. Do not enter personal, sensitive, or real emergency information into the portfolio environment.

## Repository layout

```text
src/       Domain, Application, Infrastructure, API, and MVC Web projects
tests/     Unit, SQL integration, Copilot evaluation, and load-test projects
ml/        Predictive model training utilities
tools/     Demo data and Search index provisioning utilities
infra/     Azure Bicep templates and modules
docker/    Web and API Dockerfiles
scripts/   Validation, testing, and deployment utilities
docs/      Architecture, security, testing, deployment, and portfolio evidence
```

## Further reading

- [Architecture notes](docs/architecture)
- [Security baseline](docs/security/security-baseline.md)
- [Portfolio feature verification](docs/portfolio/feature-verification.md)
- [Synthetic demo data](docs/portfolio/synthetic-demo-data.md)
- [Local demo setup](docs/portfolio/demo-script.md)
- [Portfolio screenshots](docs/portfolio/screenshots/README.md)
- [Railway showcase setup](docs/portfolio/railway-showcase.md)

## License

Project-owned code is available under the [MIT License](LICENSE). Third-party libraries, vendor assets, map tiles, models, and external services retain their own licenses and terms. The MIT license does not provide a Syncfusion license or rights to external provider content.
