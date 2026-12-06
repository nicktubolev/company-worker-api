# Company Worker API

A layered ASP.NET Core 8 REST API over three Azure-style data services, built in four phases for the *Data in Clouds* course at Igor Sikorsky Kyiv Polytechnic Institute. Each phase went in through a reviewed pull request.

| Data | Stored in |
|---|---|
| Companies | SQL Server, through EF Core with migrations |
| Corporation groups | MongoDB, through the MongoDB EF Core provider |
| Company–group links | Azure Blob Storage, one JSON blob per link (`links/company-{id}/group-{id}.json`) |
| Change events | Azure Service Bus: creating or updating a company or group publishes a mutation message |

A background consumer reads those messages back from Service Bus and counts creates and updates per entity, served at `GET /api/v1/statistics/entity-mutations`.

## Endpoints

| Route | Methods |
|---|---|
| `/api/v1/companies` | `GET`, `POST`, `GET/PUT/DELETE /{id}` |
| `/api/v1/corporationgroups` | `GET`, `POST`, `GET/PUT/DELETE /{id}` |
| `/api/v1/companies/{companyId}/corporation-groups/{groupId}/link` | `POST`, `PUT`, `DELETE` |
| `/api/v1/statistics/entity-mutations` | `GET` |

Swagger UI is served at `/swagger`.

## Layout

```
src/
  CompanyWorkerApi.Api           controllers, date validation attributes, error handling, the Service Bus consumer
  CompanyWorkerApi.Orchestrator  business logic per entity, publishes mutation messages
  CompanyWorkerApi.Model         entities, DTOs, interfaces, domain exceptions
  CompanyWorkerApi.Dal           EF Core contexts (SQL Server, MongoDB), repositories, unit of work
  CompanyWorkerApi.Platform      Azure Blob Storage and Service Bus clients
tests/
  CompanyWorkerApi.UnitTests         orchestrators and the statistics store, with Moq
  CompanyWorkerApi.IntegrationTests  endpoints through WebApplicationFactory, with Mongo2Go and an in-memory blob store
```

## Running

```sh
dotnet test tests/CompanyWorkerApi.UnitTests
dotnet test tests/CompanyWorkerApi.IntegrationTests
docker compose up   # API and SQL Server
```

The API reads the connection strings for SQL Server, MongoDB, Blob Storage and Service Bus from configuration (`appsettings.Development.json` or environment variables), which are kept out of the repo.
