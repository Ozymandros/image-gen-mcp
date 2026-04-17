# Getting Started

## Install the CLI

From the repository root:

```powershell
dotnet pack ImageGen.McpHost/ImageGen.McpHost.csproj -c Release
dotnet tool install --global ImageGen.McpHost --add-source "C:\Projects\Mcp.Server.ImageGen\ImageGen.McpHost\nupkg" --version 0.1.0
```

If already installed:

```powershell
dotnet tool update --global ImageGen.McpHost --add-source "C:\Projects\Mcp.Server.ImageGen\ImageGen.McpHost\nupkg" --version 0.1.0
```

## Run the server

```powershell
$env:STABILITY_API_KEY = "sk-..."
imagegen-mcp
```

Or for Gemini:

```powershell
$env:GEMINI_API_KEY = "AIza..."
imagegen-mcp
```

## Test with MCP Inspector

```powershell
$env:STABILITY_API_KEY = "sk-..."
$env:GEMINI_API_KEY = "AIza..."
npx @modelcontextprotocol/inspector imagegen-mcp
```