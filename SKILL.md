# ImageGen MCP Server — Project Skill

## Project Overview

This is **ImageGen MCP Server** — a C# .NET 10 MCP server for AI image generation.
It uses **Hexagonal Architecture** (Ports & Adapters) and supports two providers:
- **Stability AI** (env: `stability`, key: `STABILITY_API_KEY`)
- **Google Gemini Imagen** (env: `gemini`, key: `GEMINI_API_KEY`)

## Solution Structure

```
ImageGen.slnx
├── ImageGen.Domain/        IImageProvider, GenerationRequest, GeneratedImage, AccountBalance, Exceptions
├── ImageGen.Application/   ProviderFactory, use cases, FluentValidation, ImageGenTools (MCP tools)
├── ImageGen.Infrastructure/ StabilityAdapter, GeminiAdapter, ImageFileHelper, Polly HTTP clients
├── ImageGen.McpHost/       Program.cs — fail-fast config check + MCP stdio host
├── ImageGen.Tests/         xUnit + NSubstitute + FluentAssertions (all tests use FakeHttpMessageHandler)
└── Documentation/          DocFX site
```

## Key Conventions

- **Namespaces** match folder paths: `ImageGen.Domain.Interfaces`, `ImageGen.Application.Tools`, etc.
- **New providers** → implement `IImageProvider` in `Infrastructure/Adapters/`, register in `Infrastructure/DependencyInjection.cs`, add key check in `McpHost/Program.cs`
- **All diagnostic logs → stderr**; stdout is reserved for MCP JSON-RPC protocol traffic
- **Images** saved to disk by `ImageFileHelper.SaveAsync`; absolute file path returned to the MCP client
- **Polly** resilience applied via `AddStandardResilienceHandler` in the Infrastructure DI extension
- **Validation** runs in `GenerationRequestValidator` (FluentValidation) before any HTTP call is attempted

## Build & Test Commands

```powershell
# Build the full solution
dotnet build ImageGen.slnx

# Run all tests (no network — HTTP is mocked via FakeHttpMessageHandler)
dotnet test ImageGen.slnx

# Run with Stability AI
$env:IMAGE_PROVIDER = "stability"; $env:STABILITY_API_KEY = "sk-..."
dotnet run --project ImageGen.McpHost

# Run with Gemini
$env:IMAGE_PROVIDER = "gemini"; $env:GEMINI_API_KEY = "AIza..."
dotnet run --project ImageGen.McpHost

# Build DocFX documentation site → _site/
dotnet tool restore
dotnet build Documentation/Documentation.csproj
```

## Environment Variables

| Variable | Required | Notes |
|----------|----------|-------|
| `IMAGE_PROVIDER` | ✅ | `stability` or `gemini` — validated at startup |
| `STABILITY_API_KEY` | if stability | Stability AI REST API key |
| `GEMINI_API_KEY` | if gemini | Google AI Studio API key |
| `IMAGE_OUTPUT_DIR` | | Output directory, default `./generated-images` |

## MCP Tools Exposed

| Tool | Description |
|------|-------------|
| `image_gen_generate` | Generate image → save to disk → return absolute file path |
| `image_gen_get_credits` | Check provider credit balance (Gemini returns N/A) |
| `image_gen_info` | Show active provider, supported models, output directory |

## Key NuGet Packages

| Package | Layer |
|---------|-------|
| `ModelContextProtocol 0.9.0-preview.1` | Application, McpHost |
| `FluentValidation 11.x` | Application |
| `Microsoft.Extensions.Http.Resilience 9.x` | Infrastructure (Polly) |
| `xunit` + `NSubstitute` + `FluentAssertions` | Tests |

## Common Tasks

### Add a new provider (e.g. DALL-E 3)
1. `Infrastructure/Adapters/DallEAdapter.cs` — implement `IImageProvider`
2. `Infrastructure/Http/HttpClientNames.cs` — add named client constant
3. `Infrastructure/DependencyInjection.cs` — register client + adapter
4. `McpHost/Program.cs` — add key check in `ValidateConfiguration()` switch
5. `Tests/Unit/DallEAdapterTests.cs` — test with `FakeHttpMessageHandler`

### Add a new MCP tool
- Edit `Application/Tools/ImageGenTools.cs`
- Add a `public static async Task<string>` method with `[McpServerTool]` + `[Description]`
- Inject use-case or factory dependencies as parameters (MCP SDK resolves from DI automatically)

### Change validation rules
- Edit `Application/Validation/GenerationRequestValidator.cs`
- Add corresponding test in `Tests/Unit/GenerationRequestValidatorTests.cs`

## API References

- Stability AI REST API: https://platform.stability.ai/docs/api-reference
- Google Gemini Imagen API: https://ai.google.dev/gemini-api/docs/image-generation
- MCP .NET SDK: https://github.com/modelcontextprotocol/csharp-sdk
- Architecture docs: `Documentation/articles/architecture.md`

## MCP Tools

- `image_gen_generate(prompt, aspect_ratio?, steps?, seed?, model?)` — generates an image, saves to disk, returns the file path.
- `image_gen_get_credits()` — returns remaining credits (Stability AI) or N/A note (Gemini).
- `image_gen_info()` — returns active provider, supported models, and output directory.

## Example Workflow

1. Set `IMAGE_PROVIDER=stability` (or `gemini`) and the corresponding API key.
2. Run `dotnet run --project ImageGen.McpHost`.
3. Call `image_gen_generate` with a prompt — the server validates, calls the provider, saves the PNG, and returns the absolute path.
4. Call `image_gen_get_credits` to check remaining balance (Stability AI only).
5. Call `image_gen_info` to confirm the active provider and output directory.
