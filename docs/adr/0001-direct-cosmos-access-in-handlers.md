# Direct Cosmos SDK access in handlers, no repository or query abstraction

`CosmosContainers` is injected directly into command and query handlers: no `IGameRepository`, no separate query objects. Vertical Slice already puts the persistence code next to the feature, and the interesting part of this project is the Cosmos queries themselves (SQL, vector and full-text functions, the RU charge), which a repository layer would hide.

The Cosmos SDK is used instead of EF Core because the search queries are raw SQL and the SDK response exposes the RU charge; EF Core support for the vector and full-text functions was not checked. `Game` is a plain document model: its rules live in the FluentValidation validators and in the handler, not in the entity.

**Consequences**: handlers are coupled to the Cosmos SDK, which is acceptable since the project exists to study Cosmos and there is no plan to swap the store. Handler tests run against the Cosmos emulator instead of mocking an abstraction.
