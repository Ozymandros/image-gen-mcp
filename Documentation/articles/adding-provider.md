# Adding a New Provider

This guide shows how to add a third image generation backend (e.g. DALL-E 3) in four steps.
No changes are needed to the Domain, Application, or McpHost projects.

## Step 1 — Implement `IImageProvider`

Create `ImageGen.Infrastructure/Adapters/DallEAdapter.cs`:

```csharp
using ImageGen.Domain.Interfaces;
using ImageGen.Domain.Models;
using ImageGen.Infrastructure.Common;

namespace ImageGen.Infrastructure.Adapters;

public sealed class DallEAdapter : IImageProvider
{
    public string ProviderId  => "dalle";
    public string DisplayName => "OpenAI DALL-E 3";
    public IReadOnlyList<string> SupportedModels => ["dall-e-3"];

    private readonly IHttpClientFactory _httpFactory;
    private readonly string _apiKey;

    public DallEAdapter(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
        _apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
                  ?? throw new InvalidOperationException("OPENAI_API_KEY is not set.");
    }

    public async Task<GeneratedImage> GenerateAsync(GenerationRequest request, CancellationToken ct = default)
    {
        // ... call OpenAI Images API, download result, call ImageFileHelper.SaveAsync
        throw new NotImplementedException();
    }

    public Task<AccountBalance> GetUsageAsync(CancellationToken ct = default)
        => Task.FromResult(new AccountBalance(ProviderId, null, "N/A",
               "OpenAI bills per image — no balance endpoint available."));
}
```

## Step 2 — Register an HTTP client

In `ImageGen.Infrastructure/Http/HttpClientNames.cs` add:

```csharp
public const string DallE = "dalle";
```

In `DependencyInjection.cs` add the client and adapter:

```csharp
services.AddHttpClient(HttpClientNames.DallE).AddStandardResilienceHandler(...);
services.AddSingleton<IImageProvider, DallEAdapter>();
```

## Step 3 — Validate the API key at startup

In `ImageGen.McpHost/Program.cs` extend the `ValidateConfiguration` switch:

```csharp
"dalle" => ("OPENAI_API_KEY", "your OpenAI API key"),
```

## Step 4 — Test

Add `ImageGen.Tests/Unit/DallEAdapterTests.cs` following the same pattern as
`StabilityAdapterTests.cs` and `GeminiAdapterTests.cs` — mock the HTTP handler,
verify error mapping, and assert the file is saved correctly.

That's it. Set `IMAGE_PROVIDER=dalle` and `OPENAI_API_KEY=sk-...` and restart the server.
