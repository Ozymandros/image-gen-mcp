# Docker MCP Setup

## Build

```bash
docker build -t imagegen-mcp:local .
```

## Run (stdio)

The server uses stdio JSON-RPC. Run it attached, providing the required environment variables:

```bash
docker run --rm -i \
  -e IMAGE_PROVIDER=stability \
  -e STABILITY_API_KEY=sk-... \
  -e IMAGE_OUTPUT_DIR=/output \
  -v /host/images:/output \
  imagegen-mcp:local
```

For Google Gemini Imagen:

```bash
docker run --rm -i \
  -e IMAGE_PROVIDER=gemini \
  -e GEMINI_API_KEY=AIza... \
  -e IMAGE_OUTPUT_DIR=/output \
  -v /host/images:/output \
  imagegen-mcp:local
```

## Run with docker compose

Copy `.env.example` to `.env`, set your values, then:

```bash
docker compose run --rm imagegen-mcp
```

## Environment variables

| Variable | Required | Description |
|----------|----------|-------------|
| `IMAGE_PROVIDER` | ✅ | `stability` or `gemini` |
| `STABILITY_API_KEY` | ✅ if provider=stability | Stability AI API key |
| `GEMINI_API_KEY` | ✅ if provider=gemini | Google AI Studio API key |
| `IMAGE_OUTPUT_DIR` | | Output directory inside container (default `/output`) |

## Notes

- stdout is reserved for MCP JSON-RPC traffic; all logs and diagnostics go to stderr.
- The server performs a fail-fast configuration check on startup and exits with code 1 if `IMAGE_PROVIDER` or the matching API key is missing.

## Release images

Release workflow publishes a container image to GHCR:

- `ghcr.io/<owner>/imagegen-mcp:<tag>`
