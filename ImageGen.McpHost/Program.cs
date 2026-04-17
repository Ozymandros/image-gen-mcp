using ImageGen.Application;
using ImageGen.Application.Tools;
using ImageGen.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// ── Fail-fast: validate required configuration before starting the server ──────
ValidateConfiguration();

// ── Host setup ─────────────────────────────────────────────────────────────────
var builder = Host.CreateApplicationBuilder(args);

// Route all diagnostic logs to stderr.
// Console.Out is reserved exclusively for MCP JSON-RPC protocol traffic.
builder.Logging.AddConsole(options =>
    options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Logging.SetMinimumLevel(LogLevel.Warning);

builder.Services
    .AddImageGenInfrastructure()   // HttpClients + adapters
    .AddImageGenApplication();     // ProviderFactory, UseCases, Validators

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly(typeof(ImageGenTools).Assembly);

var host = builder.Build();
await host.RunAsync();
return;

// ── Local helpers ───────────────────────────────────────────────────────────────

/// <summary>
/// Validates that required API credentials are configured.
/// Provider selection happens per-tool-call via runtime parameters.
/// </summary>
static void ValidateConfiguration()
{
    var hasStabilityKey = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("STABILITY_API_KEY"));
    var hasGeminiKey = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY"));

    if (!hasStabilityKey && !hasGeminiKey)
    {
        Console.Error.WriteLine(
            "[ImageGen] FATAL: no provider API key found. " +
            "Set STABILITY_API_KEY and/or GEMINI_API_KEY before starting the server.");
        Environment.Exit(1);
    }
}
