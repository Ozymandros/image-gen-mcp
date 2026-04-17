using System.Net;
using System.Net.Http.Headers;
using ImageGen.Domain.Exceptions;
using ImageGen.Domain.Interfaces;
using ImageGen.Domain.Models;
using ImageGen.Infrastructure.Common;
using ImageGen.Infrastructure.Http;
using Microsoft.Extensions.Logging;

namespace ImageGen.Infrastructure.Adapters;

/// <summary>
/// Adapter for the Stability AI REST API (v2beta).
/// Endpoint used: POST /v2beta/stable-image/generate/core
/// Balance endpoint: GET /v1/user/balance
/// </summary>
public sealed class StabilityAdapter : IImageProvider
{
    private const string BaseUrl       = "https://api.stability.ai";
    private const string DefaultModel  = "sd3-large";

    // Stability-accepted aspect ratios
    private static readonly HashSet<string> SupportedRatios =
    [
        "1:1", "16:9", "21:9", "2:3", "3:2", "4:5", "5:4", "9:16", "9:21"
    ];

    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<StabilityAdapter> _logger;
    private readonly string _apiKey;

    public string ProviderId     => "stability";
    public string DisplayName    => "Stability AI";
    public IReadOnlyList<string> SupportedModels =>
    [
        "sd3-large", "sd3-large-turbo", "sd3-medium", "core"
    ];

    public StabilityAdapter(IHttpClientFactory httpFactory, ILogger<StabilityAdapter> logger)
    {
        _httpFactory = httpFactory;
        _logger      = logger;

        _apiKey = Environment.GetEnvironmentVariable("STABILITY_API_KEY")
                  ?? throw new InvalidOperationException(
                      "STABILITY_API_KEY environment variable is not set.");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // GenerateAsync
    // ──────────────────────────────────────────────────────────────────────────

    public async Task<GeneratedImage> GenerateAsync(GenerationRequest request, CancellationToken ct = default)
    {
        var model       = request.Model ?? DefaultModel;
        var aspectRatio = MapAspectRatio(request.AspectRatio);
        var endpoint    = model.StartsWith("sd3", StringComparison.OrdinalIgnoreCase)
                          ? "/v2beta/stable-image/generate/sd3"
                          : "/v2beta/stable-image/generate/core";

        _logger.LogInformation(
            "Stability: generating image with model={Model} aspect={Aspect}", model, aspectRatio);

        using var http = CreateClient();

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.Prompt),  "prompt");
        form.Add(new StringContent(aspectRatio),     "aspect_ratio");
        form.Add(new StringContent("png"),           "output_format");
        form.Add(new StringContent(model),           "model");

        if (request.Seed.HasValue)
            form.Add(new StringContent(request.Seed.Value.ToString()), "seed");

        // Stability returns raw image bytes when Accept: image/* is sent
        http.DefaultRequestHeaders.Accept.Clear();
        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("image/*"));

        var response = await http.PostAsync($"{BaseUrl}{endpoint}", form, ct);

        await EnsureSuccessAsync(response, ct);

        var imageBytes = await response.Content.ReadAsByteArrayAsync(ct);

        // Try to parse the seed from response headers (X-Seed)
        int? actualSeed = null;
        if (response.Headers.TryGetValues("seed", out var seedValues) &&
            int.TryParse(seedValues.FirstOrDefault(), out var parsedSeed))
        {
            actualSeed = parsedSeed;
        }

        var path = await ImageFileHelper.SaveAsync(
            imageBytes, request.OutputDirectory, ProviderId, actualSeed ?? request.Seed, "png", ct);

        return new GeneratedImage(path, ProviderId, model, actualSeed ?? request.Seed, "png");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // GetUsageAsync
    // ──────────────────────────────────────────────────────────────────────────

    public async Task<AccountBalance> GetUsageAsync(CancellationToken ct = default)
    {
        using var http = CreateClient();
        var response   = await http.GetAsync($"{BaseUrl}/v1/user/balance", ct);

        await EnsureSuccessAsync(response, ct);

        using var doc    = await System.Text.Json.JsonDocument.ParseAsync(
                               await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var credits      = doc.RootElement.GetProperty("credits").GetDecimal();

        return new AccountBalance(ProviderId, credits, "credits");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────────────────────

    private HttpClient CreateClient()
    {
        var client = _httpFactory.CreateClient(HttpClientNames.Stability);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
        return client;
    }

    /// <summary>Maps generic aspect ratios to Stability-accepted values.</summary>
    private static string MapAspectRatio(string generic)
    {
        // Stability supports a larger set than Gemini, so most pass through unchanged.
        if (SupportedRatios.Contains(generic)) return generic;

        // Fallback mappings for ratios Stability doesn't accept natively
        return generic switch
        {
            "4:3"  => "3:2",   // closest match
            "3:4"  => "2:3",
            _      => "1:1"
        };
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode) return;

        var body = await response.Content.ReadAsStringAsync(ct);

        _logger.LogError("Stability API error {Status}: {Body}", response.StatusCode, body);

        throw response.StatusCode switch
        {
            HttpStatusCode.TooManyRequests => new RateLimitExceededException(ProviderId, body),
            HttpStatusCode.PaymentRequired => new InsufficientCreditsException(ProviderId, body),
            _ => new DomainException($"[{ProviderId}] HTTP {(int)response.StatusCode}: {body}")
        };
    }
}
