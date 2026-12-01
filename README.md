# game-lens

[![CI](https://github.com/grabreu/game-lens/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/grabreu/game-lens/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/grabreu/game-lens?style=flat-square)](LICENSE)

Games catalog API with search by meaning ("dark metroidvania") on Azure Cosmos DB, exposing four search engines as separate endpoints: simple, full-text, vector and hybrid.

> Status: in development. Catalog CRUD, the title filter and the vector, full-text and hybrid searches are implemented and were checked by hand against the Azure deployment (Container Apps and Cosmos DB); the full-text and hybrid searches have no automated tests, because the Cosmos DB emulator does not support them.

## Tech stack

.NET 11 · Minimal API · Mediator · FluentValidation · Desfecho · Azure Cosmos DB for NoSQL · .NET Aspire (local development) · xUnit · Reqnroll · Testcontainers · GitHub Actions

## Features

- **Catalog**: create a game, get it by id, list games page by page, replace a game's details and delete a game. A game has a title, description, year, genres and platforms (all required), and optional developers and publishers.
- **Normalized input**: text is trimmed; genres, platforms, developers and publishers are also lowercased and deduplicated, so they can be searched and compared reliably.
- **Validation**: invalid requests return `400` with the error per field.

See [docs/architecture.md](docs/architecture.md) for the domain model and the create flow, and [docs/adr/](docs/adr/) for the reasoning behind the decisions.

## Endpoints

| Method | Route | Result |
|--------|-------|--------|
| `POST` | `/games` | `201` with the created game and a `Location` header; `400` on validation errors; `500` if the embedding cannot be generated |
| `GET` | `/games/{gameId}` | `200` with the game; `400` for an empty id; `404` if not found or if the id is not a GUID |
| `PUT` | `/games/{gameId}` | `200` with the updated game; `400` on validation errors; `404` if not found or if the id is not a GUID; `500` if the embedding cannot be generated |
| `DELETE` | `/games/{gameId}` | `204` with no body; `400` for an empty id; `404` if not found or if the id is not a GUID |
| `GET` | `/games?pageSize=&title=&cursor=` | `200` with `{ items, nextCursor }`, ordered by title; `400` for a `pageSize` outside 1 to 100, a blank or over-long `title`, or an invalid `cursor` |

`GET /games/search/vector?q=&top=` finds the games closest in meaning to `q` (for example "dark metroidvania"), best match first: `200` with a list of `{ game, score }` (`score` is the cosine similarity); `top` is 1 to 50 and defaults to 10; `400` for an empty or over-long `q` or a `top` outside the range. Only games with an embedding appear.

`GET /games/search/fulltext?q=&top=` ranks the games by how well their title and description match the words of `q` (BM25), and `GET /games/search/hybrid?q=&top=` fuses that ranking with the vector one (Reciprocal Rank Fusion). Both return `200` with a list of games, best match first, without a score; `q` and `top` follow the same rules as the vector search. Neither runs against the emulator: they need the Azure account, whose container is defined in [infra/](infra/).

The request body of `POST /games` has the game fields without `id`; `PUT /games/{gameId}` takes the same body and replaces the whole game. `pageSize` defaults to 20; `title` keeps only the games whose title contains it, ignoring case (up to 100 characters); pass the returned `nextCursor` as `cursor` to get the next page, and a `null` `nextCursor` means the last page. The Scalar UI at `/` lists the endpoints.

## Development

Requires the .NET 11 SDK, Docker and the Aspire CLI. The AppHost starts the Cosmos DB emulator (persistent container) with the `gamelens` database and the `games` container (partition key `/id`), and an Ollama container (persistent, with a data volume) serving the `nomic-embed-text` embedding model (768 dimensions), and passes both to the API as configuration:

```powershell
dotnet run --project src/GameLens.AppHost --launch-profile https
```

The functional and acceptance tests start their own Cosmos DB emulator container, so they need Docker too:

```powershell
dotnet test
```

## Deployment

[infra/](infra/) has the Bicep for the `gamelens` database and `games` container in the shared Cosmos DB account and for the Container App; `.github/workflows/cd.yml` builds the image and updates the app on every push to `main`. [scripts/seed-games.ps1](scripts/seed-games.ps1) loads the dataset through the API and skips the titles already present:

```powershell
./scripts/seed-games.ps1 -BaseUrl https://<app-fqdn>
```

## Dataset

[data/games.json](data/games.json) has 1,126 games. Title, year, developers, publishers, platforms and genres come from Wikidata (CC0): 1,000 games picked by the number of Wikipedia languages with an article about the game (15 or more), plus 126 well-known games added by hand from Wikidata lookups. A few missing developers and publishers were filled from memory. Platforms and genres were reviewed from memory and may contain errors. The descriptions are original, written by an LLM, and may be inaccurate.

## License

Licensed under the [MIT License](LICENSE).
