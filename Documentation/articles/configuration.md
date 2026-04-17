# Configuration

Only provider API keys are configured through environment variables.
Provider selection and other request options are passed as method arguments at runtime.

## Required Variables

### API Key (provider-dependent)

| Provider | Variable |
|----------|----------|
| `stability` | `STABILITY_API_KEY` |
| `gemini` | `GEMINI_API_KEY` |

The server validates that a valid key is available for the provider being used.

## Runtime Parameters (not environment variables)

| Parameter | Description |
|-----------|-------------|
| `provider` | Backend to use (`stability` or `gemini`) |
| `outputDirectory` | Directory where generated images are saved |

## Example — PowerShell

```powershell
$env:STABILITY_API_KEY = "sk-..."
dotnet run --project ImageGen.McpHost
```

## Example — Claude Desktop `claude_desktop_config.json`

```json
{
  "mcpServers": {
    "image-gen": {
      "command": "dotnet",
      "args": ["run", "--project", "C:\\path\\to\\ImageGen.McpHost", "--no-build"],
      "env": {
        "STABILITY_API_KEY": "sk-..."
      }
    }
  }
}
```

## Example — Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/runtime:10.0
COPY publish/ app/
ENV GEMINI_API_KEY=...
ENTRYPOINT ["dotnet", "app/imagegen-mcp.dll"]
```
