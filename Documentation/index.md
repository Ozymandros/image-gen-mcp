# ImageGen MCP Server

A **provider-agnostic** [Model Context Protocol](https://modelcontextprotocol.io) server for AI image generation.
Switch between **Stability AI** and **Google Gemini Imagen** using runtime tool arguments — your MCP client never notices the difference.

## Quick Start

```bash
# 1. Build
dotnet build ImageGen.slnx

# 2. Configure API key
$env:STABILITY_API_KEY = "sk-..."      # or $env:GEMINI_API_KEY for Gemini

# 3. Run
dotnet run --project ImageGen.McpHost
```

## Available Tools

| Tool | Description |
|------|-------------|
| `image_gen_generate` | Generate an image from a text prompt |
| `image_gen_get_credits` | Check remaining credits / quota |
| `image_gen_info` | Show active provider and supported models |

## Architecture

The server follows **Hexagonal Architecture** (Ports & Adapters):

- **`ImageGen.Domain`** — pure interfaces and value objects; no external dependencies
- **`ImageGen.Application`** — use cases, provider factory, FluentValidation, MCP tool definitions
- **`ImageGen.Infrastructure`** — Stability AI and Gemini adapters with Polly resilience
- **`ImageGen.McpHost`** — thin console host that wires everything together

See [Architecture](articles/architecture.md) for a detailed walkthrough.

## More Documentation

- Project docs hub: [Open docs section](/docs/)
- Getting started: [Read getting started](/docs/getting-started.html)
- Integration policy: [Read SDK integration policy](/docs/sdk-integration-policy.html)
