# Introduction

ImageGen MCP Server exposes AI image generation to any MCP-compatible client (Claude, Cursor, VS Code Copilot, etc.)
through a stable, provider-agnostic tool surface.

## Why "provider-agnostic"?

Different AI image providers have different pricing, rate limits, and model availability.
By hiding the provider behind the `IImageProvider` port, you can:

- Switch from Stability AI to Gemini by changing one environment variable and restarting the server.
- Add a third provider (e.g., DALL-E 3) by implementing `IImageProvider` in Infrastructure — **zero changes** to tools or business logic.
- Write tests against mock providers without touching HTTP.

## Supported Providers

| Provider | `IMAGE_PROVIDER` value | API key env-var | Credit endpoint |
|----------|------------------------|-----------------|-----------------|
| Stability AI | `stability` | `STABILITY_API_KEY` | Yes (`/v1/user/balance`) |
| Google Gemini Imagen | `gemini` | `GEMINI_API_KEY` | No (billed per request) |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An API key for at least one supported provider
- An MCP-compatible client (Claude Desktop, etc.)
