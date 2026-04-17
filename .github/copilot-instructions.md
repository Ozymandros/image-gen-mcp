# GitHub Copilot — repository custom instructions

Persistent guidance for this repository. See [Adding repository custom instructions](https://docs.github.com/en/copilot/how-tos/configure-custom-instructions/add-repository-instructions).

## What this repository is

**ImageGen MCP Server** — a provider-agnostic C# .NET 10 MCP server for AI image generation.
- Supports **Stability AI** (`IMAGE_PROVIDER=stability`) and **Google Gemini Imagen** (`IMAGE_PROVIDER=gemini`).
- Uses **Hexagonal Architecture**: Domain → Application → Infrastructure; McpHost is the inbound adapter.
- **Critical rule**: `stdout` is reserved for MCP JSON-RPC protocol traffic. All diagnostic output must go to `stderr`.

## Solution layout

| Area | Project |
|------|---------|
| Pure domain — interfaces, models, exceptions | `ImageGen.Domain/` |
| Use cases, ProviderFactory, FluentValidation, MCP tools | `ImageGen.Application/` |
| HTTP adapters (Stability, Gemini), Polly, ImageFileHelper | `ImageGen.Infrastructure/` |
| Console host — fail-fast config check, MCP bootstrap | `ImageGen.McpHost/` |
| xUnit tests — all HTTP mocked via FakeHttpMessageHandler | `ImageGen.Tests/` |
| DocFX documentation site | `Documentation/` |

Solution file: **`ImageGen.slnx`**

## Build, test, and validation

```powershell
dotnet restore ImageGen.slnx
dotnet build ImageGen.slnx -c Release --no-restore
dotnet test ImageGen.slnx -c Release --no-build
```

Docker image check: `docker build -t imagegen-mcp:local .` from repo root.

## Key conventions

- **New providers**: implement `IImageProvider` in `Infrastructure/Adapters/`, register in `Infrastructure/DependencyInjection.cs`, add key validation in `McpHost/Program.cs`.
- **New MCP tools**: add a static method to `Application/Tools/ImageGenTools.cs` decorated with `[McpServerTool]` and `[Description]`. DI injects dependencies automatically.
- **Tests**: use `FakeHttpMessageHandler` + `HttpClientFactoryHelper` — never hit the real network.
- **Validation**: `GenerationRequestValidator` (FluentValidation) — runs before any HTTP call.
- **Image output**: `ImageFileHelper.SaveAsync` writes to `IMAGE_OUTPUT_DIR`; return the absolute path to the MCP client.

## Environment variables

| Variable | Notes |
|----------|-------|
| `IMAGE_PROVIDER` | `stability` or `gemini` — validated at startup |
| `STABILITY_API_KEY` | Required when `IMAGE_PROVIDER=stability` |
| `GEMINI_API_KEY` | Required when `IMAGE_PROVIDER=gemini` |
| `IMAGE_OUTPUT_DIR` | Output directory, default `./generated-images` |

## C# and design preferences

- Prefer **clear names**, **small focused types**, and **early returns** for error paths.
- Use **XML documentation** on all public APIs.
- Respect **nullable reference types** (`<Nullable>enable</Nullable>` is on everywhere).
- Keep changes **scoped** to the task; explain non-obvious tradeoffs briefly.

## Git and collaboration

- Do **not** merge into or push to protected branches without explicit permission.
- Do **not** open pull requests unless asked.
- Treat **API keys and credentials** as sensitive — never commit them; use environment variables.
