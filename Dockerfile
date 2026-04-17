FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "ImageGen.slnx"
RUN dotnet publish "ImageGen.McpHost/ImageGen.McpHost.csproj" -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /out ./

# Required: set IMAGE_PROVIDER and the matching API key at runtime.
# Example: docker run -e IMAGE_PROVIDER=stability -e STABILITY_API_KEY=sk-... -e IMAGE_OUTPUT_DIR=/output -v /host/images:/output imagegen-mcp
ENV IMAGE_PROVIDER=""
ENV STABILITY_API_KEY=""
ENV GEMINI_API_KEY=""
ENV IMAGE_OUTPUT_DIR="/output"

# Stdio MCP server — stdout is reserved for JSON-RPC protocol traffic.
ENTRYPOINT ["./imagegen-mcp"]
