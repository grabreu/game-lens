# Embeddings in their own module, `text-embedding-3-small` at 1536 dimensions

Text embeddings live in `GameLens.Embeddings`, behind a small interface in `GameLens.Embeddings.Contracts` (`IEmbeddingService`: text in, vector out). `GameLens.Games` will depend only on the contracts, so it carries no AI or provider packages. The module wraps `IEmbeddingGenerator` from `Microsoft.Extensions.AI` and picks the provider by configuration:

- **Azure OpenAI** (`AzureOpenAIClient`, Entra ID, no API key) with the `text-embedding-3-small` deployment of the shared Foundry account, 1536 dimensions (the model default).
- **Ollama** (the OpenAI protocol over `/v1/`) with `nomic-embed-text`, 768 dimensions, started by the AppHost so local runs and development cost nothing.

Tests use a fake generator and never call a provider.

`Embeddings:Dimensions` is configuration, and the service fails if the model returns another size. The vector policy of the Cosmos container has to use the same number, and a container's dimensions cannot be changed in place, so changing the model or the size later means re-embedding every game into a new container.

**Consequences**: local and Azure vectors have different sizes and quality, so search results are not comparable between environments, and each environment's container is created with its own dimensions. A separate module costs two projects and an adapter, accepted to keep provider packages out of the games module.
