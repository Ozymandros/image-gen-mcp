#!/usr/bin/env bash
set -euo pipefail
dotnet pack ./ImageGen.McpHost/ImageGen.McpHost.csproj -c Release
dotnet tool install --global --add-source ./ImageGen.McpHost/nupkg imagegen-mcp
