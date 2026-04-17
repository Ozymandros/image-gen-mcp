using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using ImageGen.Domain.Exceptions;
using ImageGen.Domain.Interfaces;
using ImageGen.Domain.Models;
using ImageGen.Infrastructure.Common;
using ImageGen.Infrastructure.Http;
using Microsoft.Extensions.Logging;

namespace ImageGen.Infrastructure.Adapters;

/// <summary>
/// Adapter for the Google Gemini Imagen API.
/// Endpoint: POST https://generativelanguage.googleapis.com/v1beta/models/{model}:predict
/// Auth: ?key={GEMINI_API_KEY} query parameter.
/// </summary>
public sealed class GeminiAdapter : IImageProvider
{
    private const string BaseUrl      = "https://generativelanguage.googleapis.com";
    private const string DefaultModel = "imagen-3.0-generate-002";

    // Aspect ratios accepted by Imagen 3
    private static readonly Dictionary<string, string> AspectRatioMap = new()
    {
        ["1:1"]  = "1:1",
        ["4:3"]  = "4:3",
        ["3:4"]  = "3:4",
        ["16:9"] = "16:9",
        ["9:16"] = "9:16",
        // Fallbacks for ratios not natively supported
        ["2:3"]  = "3:4",
        ["3:2"]  = "4:3",
        ["21:9"] = "16:9",
        ["9:21"] = "9:16",
        ["4:5"]  = "3:4",
        ["5:4"]  = "4:3",
    };

    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<GeminiAdapter> _logger;
    private readonly string _apiKey;

    public string ProviderId  => "gemini";
    public string DisplayName => "Google Gemini Imagen";
    public IReadOnlyList<string> SupportedModels =>
    [
        "imagen-3.0-generate-002",
        "imagen-3.0-fast-generate-001"
    ];

    public GeminiAdapter(IHttpClientFactory httpFactory, ILogger<GeminiAdapter> logger)
    {
        _httpFactory = httpFactory;
        _logger      = logger;

        _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                  ?? throw new InvalidOperationException(
                      "GEMINI_API_KEY environment variable is not set.");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // GenerateAsync
    // ──────────────────────────────────────────────────────────────────────────

    public async Task<GeneratedImage> GenerateAsync(GenerationRequest request, CancellationToken ct = default)
    {
        var model       = request.Model ?? DefaultModel;
        var aspectRatio = MapAspectRatio(request.AspectRatio);

        _logger.LogInformation(
            "Gemini: generating image with model={Model} aspect={Aspect}", model, aspectRatio);

        var url = $"{BaseUrl}/v1beta/models/{model}:predict?key={_apiKey}";

        var parameters = new JsonObject
        {
            ["sampleCount"] = 1,
            ["aspectRatio"] = aspectRatio
        };

        if (request.Seed.HasValue)
            parameters["seed"] = request.Seed.Value;

        var body = new JsonObject
        {
            ["instances"]  = new JsonArray { new JsonObject { ["prompt"] = request.Prompt } },
            ["parameters"] = parameters
        };

        using var http     = _httpFactory.CreateClient(HttpClientNames.Gemini);
        var response       = await http.PostAsJsonAsync(url, body, ct);

        await EnsureSuccessAsync(response, ct);

        using var doc      = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        var predictions    = doc.RootElement.GetProperty("predictions");

        if (predictions.GetArrayLength() == 0)
            throw new DomainException($"[{ProviderId}] No predictions returned by the API.");

        var prediction     = predictions[0];
        var b64            = prediction.GetProperty("bytesBase64Encoded").GetString()
                             ?? throw new DomainException($"[{ProviderId}] Missing image data in response.");
        var mimeType       = prediction.TryGetProperty("mimeType", out var mt)
                             ? mt.GetString() ?? "image/png"
                             : "image/png";
        var format         = mimeType.Split('/').Last();

        var imageBytes = Convert.FromBase64String(b64);

        var path = await ImageFileHelper.SaveAsync(
            imageBytes, request.OutputDirectory, ProviderId, request.Seed, format, ct);

        return new GeneratedImage(path, ProviderId, model, request.Seed, format);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // GetUsageAsync — Gemini is billed per request; no credit endpoint exists.
    // ──────────────────────────────────────────────────────────────────────────

    public Task<AccountBalance> GetUsageAsync(CancellationToken ct = default)
        => Task.FromResult(new AccountBalance(
               ProviderId,
               Credits: null,
               Unit: "N/A",
               Note: "Gemini is billed per request via Google Cloud. No credit balance endpoint is available."));

    // ──────────────────────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static string MapAspectRatio(string generic)
        => AspectRatioMap.TryGetValue(generic, out var mapped) ? mapped : "1:1";

    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode) return;

        var body = await response.Content.ReadAsStringAsync(ct);

        _logger.LogError("Gemini API error {Status}: {Body}", response.StatusCode, body);

        throw response.StatusCode switch
        {
            HttpStatusCode.TooManyRequests => new RateLimitExceededException(ProviderId, body),
            _ => new DomainException($"[{ProviderId}] HTTP {(int)response.StatusCode}: {body}")
        };
    }
}
