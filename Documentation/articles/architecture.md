# Architecture

The server uses **Hexagonal Architecture** (also called Ports & Adapters) to guarantee that
business logic never depends on infrastructure details.

```
┌──────────────────────────────────────────────────────┐
│                   ImageGen.McpHost                   │  ← Inbound adapter (MCP / stdio)
│  Program.cs · DI wiring · Fail-fast env validation  │
└───────────────────────┬──────────────────────────────┘
                        │
┌───────────────────────▼──────────────────────────────┐
│                 ImageGen.Application                 │  ← Use cases, tools, validation
│  ProviderFactory · GenerateImageUseCase              │
│  GetCreditsUseCase · ImageGenTools (MCP tools)       │
│  GenerationRequestValidator (FluentValidation)       │
└───────────────────────┬──────────────────────────────┘
                        │ IImageProvider (Port)
┌───────────────────────▼──────────────────────────────┐
│                  ImageGen.Domain                     │  ← Pure domain, zero dependencies
│  IImageProvider · GenerationRequest · GeneratedImage │
│  AccountBalance · DomainException hierarchy          │
└──────────────────────────────────────────────────────┘
                        ▲ IImageProvider (Port)
┌───────────────────────┴──────────────────────────────┐
│               ImageGen.Infrastructure                │  ← Outbound adapters (HTTP)
│  StabilityAdapter · GeminiAdapter                   │
│  ImageFileHelper · ResilientHttpClient (Polly)       │
└──────────────────────────────────────────────────────┘
```

## Dependency Rule

Dependencies point **inward only**:

- `McpHost` → `Application` + `Infrastructure`
- `Application` → `Domain`
- `Infrastructure` → `Domain`
- `Domain` → nothing

## Key Design Decisions

### ProviderFactory over named services

All `IImageProvider` implementations are registered in DI. `ProviderFactory` enumerates them
at runtime and selects the one whose `ProviderId` matches `IMAGE_PROVIDER`.
This means registering a new provider requires only adding it to `DependencyInjection.cs` — no factory switch.

### Fail-fast at startup

`Program.cs` validates `IMAGE_PROVIDER` and the corresponding API key before the MCP server starts.
This surfaces misconfiguration immediately (exit code 1 with a descriptive message)
rather than failing silently on the first tool call.

### Logs → stderr, protocol → stdout

The MCP stdio transport uses `stdout` for JSON-RPC frames.
All diagnostic output (including Polly retry events) is routed to `stderr`
via `LogToStandardErrorThreshold = LogLevel.Trace`.

### Images saved to disk

Raw image bytes are written to `IMAGE_OUTPUT_DIR` by `ImageFileHelper.SaveAsync`.
The MCP tool returns the absolute file path so the client can open or display the file directly.
Filenames embed the provider id, UTC timestamp, and seed for traceability.

### Polly resilience

Both HTTP clients use `AddStandardResilienceHandler` (Microsoft.Extensions.Http.Resilience)
with 3 retries, jitter, and a total timeout. Provider-specific rate limits (HTTP 429) that
survive all retries are mapped to `RateLimitExceededException` and surfaced to the MCP client
as a readable error string.
