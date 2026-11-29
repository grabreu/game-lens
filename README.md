# game-lens

[![CI](https://github.com/grabreu/game-lens/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/grabreu/game-lens/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/grabreu/game-lens?style=flat-square)](LICENSE)

Games catalog API with search by meaning ("dark metroidvania") on Azure Cosmos DB, exposing four search engines as separate endpoints: simple, full-text, vector and hybrid.

## Status

In development. Only create and get by id are implemented; the search engines are not.

## Tech stack

.NET (Vertical Slice, Minimal API) · Mediator · FluentValidation · Desfecho · Azure Cosmos DB for NoSQL · .NET Aspire (local orchestration).

Planned: Azure OpenAI embeddings, Azure App Service. TODO: confirm and document once implemented.

## Endpoints

| Method | Route | Result |
|--------|-------|--------|
| `POST` | `/games` | `201` with the created game and a `Location` header; `400` on validation errors |
| `GET` | `/games/{gameId}` | `200` with the game; `400` for an empty id; `404` if not found or if the id is not a GUID |

A game is `{ "id": "<guid>", "title": "<string>" }`. The request body of `POST /games` is `{ "title": "<string, required, max 200>" }`. The Scalar UI at `/` lists them.

## Running locally

Requires Docker and the Aspire CLI. The AppHost starts the Cosmos DB emulator (persistent container) with the `gamelens` database and the `games` container (partition key `/id`), and passes the connection string to the API:

```powershell
dotnet run --project src/GameLens.AppHost --launch-profile https
```

## Tests

Requires Docker: the functional and acceptance tests start a Cosmos DB emulator container.

```powershell
dotnet test
```

## Configuration

The API reads the `Cosmos` section (`appsettings.json` lists the keys):

| Key | Meaning |
|-----|---------|
| `DatabaseName`, `GamesContainerName` | Database and container names |
| `ConnectionString` | Emulator (local); the client uses Gateway mode |
| `Endpoint` | Azure account URL; the client authenticates with `DefaultAzureCredential` (not verified against Azure yet) |

One of `ConnectionString` or `Endpoint` is required; startup fails otherwise. Locally the AppHost sets `ConnectionString` through the `Cosmos__ConnectionString` environment variable. TODO: document the Azure deployment once it exists.

## License

Licensed under the [MIT License](LICENSE).
