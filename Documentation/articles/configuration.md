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
dotnet pack ImageGen.McpHost/ImageGen.McpHost.csproj -c Release
dotnet tool install --global ImageGen.McpHost --add-source "C:\Projects\Mcp.Server.ImageGen\ImageGen.McpHost\nupkg" --version 0.1.0
$env:STABILITY_API_KEY = "sk-..."
imagegen-mcp
```

## Example — Claude Desktop `claude_desktop_config.json`

```json
{
  "mcpServers": {
    "image-gen": {
      "command": "imagegen-mcp",
      "args": [],
      "env": {
        "STABILITY_API_KEY": "sk-..."
      }
    }
  }
}
```

## Example — MCP Inspector

```powershell
$env:STABILITY_API_KEY = "sk-..."
$env:GEMINI_API_KEY = "AIza..."
npx @modelcontextprotocol/inspector imagegen-mcp
```

## Example — Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/runtime:10.0
COPY publish/ app/
ENV GEMINI_API_KEY=...
ENTRYPOINT ["dotnet", "app/imagegen-mcp.dll"]
```
