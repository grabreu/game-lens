# game-lens

## Repository

Games catalog API with search by meaning ("dark metroidvania") on Azure Cosmos DB, exposing four search engines (simple, full-text, vector, hybrid) as separate endpoints. Portfolio and study project; recreates Product Catalog in a games domain.

Read `README.md` before making changes, and `docs/architecture.md` for the domain model and the create flow. Significant, hard-to-reverse decisions are recorded in `docs/adr/`; check it before revisiting one, and add an entry when making a new one.

## General Rules

- Keep changes scoped to the requested change.
- Prefer existing patterns over introducing new abstractions.
- Do not add dependencies unless they are necessary.
- Do not fill gaps with assumptions when the user hasn't given the information: ask, or mark it as pending.
- Do not claim a validation command passed unless it was actually run.
- Code, comments, commit messages, and documentation are always written in English.
- Do not use em dashes; use a comma, colon, semicolon, parentheses, or a separate sentence instead.

## Git

- Do not create or switch branches unless explicitly requested.
- Do not create commits unless explicitly requested.
- Do not push unless explicitly requested.
- Keep commits focused on the requested change.
- Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) (`type: summary`).

## Documentation

### Audience

Future-you revisiting this months later, or someone browsing the portfolio to see how it works.
Not onboarding material; keep it concise and skimmable.

### Content Rules

- State facts concisely. Avoid unnecessary explanations or trailing rationale.
- Do not document information that is already obvious from the repository structure or configuration.
- Do not invent features, API shapes, or future direction: mark undecided things as TODO.
- Document a capability only after it is implemented and verified.
- Use proper Markdown headings (`##`, `###`), not bold text as headings.

---

## Project-Specific Guidelines

### Source

- `src/GameLens.Api`: Minimal API host (OpenAPI document and Scalar UI).
- `src/GameLens.AppHost`: Aspire AppHost that orchestrates the API.
- `src/GameLens.ServiceDefaults`: shared Aspire defaults (telemetry, health checks, resilience, service discovery).
- `src/GameLens.Games`: games module implementation (features by slice under `Features/`, Cosmos access under `Data/`, registered by `AddGamesModuleServices`).
- `src/GameLens.Games.Contracts`: games module public contracts (`GameDto`).
- `src/GameLens.Embeddings`: text embeddings (`AddEmbeddingsModuleServices`); wraps `IEmbeddingGenerator` and picks Azure OpenAI or Ollama by the `Embeddings` configuration section. See `docs/adr/0002-embeddings-module-and-model.md`.
- `src/GameLens.Embeddings.Contracts`: embeddings module public contract (`IEmbeddingService`, no packages).
- `infra/`: Bicep for the Azure side, deployed manually with `az deployment group create`: `main.bicep` calls `modules/cosmos.bicep`, which creates the `gamelens` database and `games` container (vector and full-text policies) in the shared account provisioned by azure-infra.
- `tests/GameLens.Embeddings.Tests`: xUnit v3 unit tests for the embeddings module with a fake generator; no provider is called.
- `tests/GameLens.Games.Tests`: xUnit v3 tests for the games module. `Unit/` covers validators; `Functional/` sends commands and queries through Mediator against a Cosmos DB emulator container (Testcontainers, needs Docker) shared by all functional tests via `FunctionalTestFixture`. Both mirror `Features/<Feature>/`.
- `tests/GameLens.Api.Tests`: acceptance tests for the API over HTTP with Reqnroll (Gherkin) on xUnit v3. Features live in `Acceptance/Features/`, step definitions in `Acceptance/Steps/` (`Common/` for shared steps, `Games/` split into Given, When and Then). `AcceptanceTestHooks` starts one Cosmos DB emulator container (Testcontainers, needs Docker) and one `AcceptanceTestFactory` for the whole run. Generated `*.feature.cs` files are git-ignored.

Each feature is a slice (`Command` or `Query`, handler, validator) dispatched with Mediator from the endpoint in `GameLens.Api/Apis`. `ValidationBehavior` runs the FluentValidation validators and handlers return Desfecho `Result<GameDto>`, mapping the stored `Game` model to the DTO in the handler; results are mapped to HTTP by Desfecho.AspNetCore.

Target framework, nullable, and implicit usings come from `Directory.Build.props`; package versions come from `Directory.Packages.props`.

### Validation

Run `dotnet restore`, `dotnet format --no-restore --verify-no-changes --severity info`, `dotnet build --no-restore -c Release` and `dotnet test --no-build -c Release` (needs Docker) before considering a change done; CI (`.github/workflows/ci.yml`) runs the same on push/PR to `main`.

### Open Questions

- TODO: verify the full-text and hybrid queries against the Azure account (the emulator lacks `FullTextScore` and RRF, so they have no automated tests) and whether the account needs a feature enabled for the full-text policy.
- TODO: a separate HTTP response type for the other endpoints, only if their shape diverges from the module contract (they return `GameDto` directly for now; `GET /games` already returns `GamesPageResponse`, because it exposes `nextCursor`).
- TODO: the vector search is not yet verified against the Azure container, which uses `quantizedFlat` with `/embedding/*` excluded from the indexing policy (the emulator only accepts `diskANN` without the exclusion).
- TODO: in CI (Linux emulator), `ORDER BY` queries return every document in one page and ignore `MaxItemCount`, so the page size of `GET /games` is only verified locally on Windows and not against a real account.
