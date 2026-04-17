# API Key Management Policy

This document describes how the ImageGen MCP Server handles provider API keys and credentials.

## Principles

- API keys are **never committed to source control**. Use environment variables exclusively.
- The server performs a **fail-fast check** at startup: if `IMAGE_PROVIDER` is missing or unknown, or if the required API key for the active provider is absent, the process exits with code 1 and a descriptive error message before accepting any MCP connections.
- Keys are read once at startup; the server does not re-read environment variables during operation.

## Required variables per provider

| Provider (`IMAGE_PROVIDER`) | Required key | Where to obtain |
|-----------------------------|--------------|-----------------|
| `stability` | `STABILITY_API_KEY` | [platform.stability.ai](https://platform.stability.ai/) |
| `gemini` | `GEMINI_API_KEY` | [aistudio.google.com](https://aistudio.google.com/) |

## Local development

Set environment variables in your shell session or use a `.env` file (never commit it):

```powershell
$env:IMAGE_PROVIDER    = "stability"
$env:STABILITY_API_KEY = "sk-..."
$env:IMAGE_OUTPUT_DIR  = "C:\images"
dotnet run --project ImageGen.McpHost
```

## Docker

Pass keys at runtime via `-e` flags or a `--env-file`:

```bash
docker run --rm -i \
  -e IMAGE_PROVIDER=stability \
  -e STABILITY_API_KEY=sk-... \
  imagegen-mcp:local
```

## CI / CD

Store keys as **repository secrets** in GitHub Actions. Reference them via `${{ secrets.STABILITY_API_KEY }}` in workflow files — never hard-code them in YAML.

## Adding a new provider

When implementing a new `IImageProvider`, add startup validation for its key in `ImageGen.McpHost/Program.cs` following the same fail-fast pattern as the existing providers.
