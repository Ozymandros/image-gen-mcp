# Introduction

This site documents the public .NET surface of the **ImageGen MCP Server**: domain interfaces and models, application use cases and MCP tools, infrastructure adapters, and the console host.

Conceptual pages here complement XML documentation comments emitted from the projects during `dotnet build`.

## Architecture overview

The server follows Hexagonal Architecture (Ports & Adapters):

- **ImageGen.Domain** — pure interfaces (`IImageProvider`), value objects (`GenerationRequest`, `GeneratedImage`, `AccountBalance`), and domain exceptions. No dependencies on other projects.
- **ImageGen.Application** — use cases (`GenerateImageUseCase`, `GetCreditsUseCase`), `ProviderFactory`, FluentValidation validators, and MCP tool definitions (`ImageGenTools`).
- **ImageGen.Infrastructure** — concrete HTTP adapters (`StabilityAdapter`, `GeminiAdapter`), `ImageFileHelper`, Polly resilience pipelines, and DI registration.
- **ImageGen.McpHost** — thin console host; fail-fast configuration check, MCP server bootstrap, stderr logging.

## Key conventions

- All diagnostic output goes to **stderr**; stdout is reserved exclusively for MCP JSON-RPC traffic.
- Switching providers requires only changing the `IMAGE_PROVIDER` environment variable — no code changes.
- Adding a new provider means implementing `IImageProvider` in Infrastructure and registering it in `DependencyInjection.cs` — zero changes to Application or Domain.
