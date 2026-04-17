# Provider Capability Matrix

Comparison of the two built-in providers across the generic API surface exposed by `IImageProvider`.

| Capability | Stability AI | Google Gemini Imagen | Notes |
|---|---|---|---|
| `GenerateAsync` | ✅ | ✅ | Both providers supported |
| `GetUsageAsync` (credits) | ✅ Returns decimal credits | ⚠️ Returns N/A note | Gemini has no public credit endpoint |
| Aspect ratio: 1:1 | ✅ | ✅ | |
| Aspect ratio: 16:9 | ✅ | ✅ | |
| Aspect ratio: 9:16 | ✅ | ✅ | |
| Aspect ratio: 4:3 | ⚠️ Mapped to 3:2 | ✅ | Stability maps to nearest supported |
| Aspect ratio: 3:4 | ⚠️ Mapped to 2:3 | ✅ | Stability maps to nearest supported |
| Aspect ratio: 2:3 | ✅ | ⚠️ Mapped to 3:4 | Gemini maps to nearest supported |
| Aspect ratio: 3:2 | ✅ | ⚠️ Mapped to 4:3 | Gemini maps to nearest supported |
| Aspect ratio: 21:9 | ✅ | ⚠️ Mapped to 16:9 | Gemini maps to nearest supported |
| Aspect ratio: 9:21 | ✅ | ⚠️ Mapped to 9:16 | Gemini maps to nearest supported |
| Aspect ratio: 4:5 | ✅ | ⚠️ Mapped to 3:4 | Gemini maps to nearest supported |
| Aspect ratio: 5:4 | ✅ | ⚠️ Mapped to 4:3 | Gemini maps to nearest supported |
| Seed / reproducibility | ✅ | ✅ | Seed passed in request body |
| Model override | ✅ sd3-large, core | ✅ imagen-3.0-generate-002 | Each provider has own model list |
| Steps parameter | ✅ | ❌ Ignored | Gemini doesn't expose inference steps |
| Output format | PNG bytes | PNG (base64 decoded) | Both saved as .png files |
| Polly resilience | ✅ 3 retries + jitter | ✅ 3 retries + jitter | Same resilience pipeline for both |

## Adding a new provider

Implement `IImageProvider` in `ImageGen.Infrastructure/Adapters/`, register it in `ImageGen.Infrastructure/DependencyInjection.cs`, and add key validation in `ImageGen.McpHost/Program.cs`. No changes needed in Application or Domain. See `Documentation/articles/adding-provider.md` for a step-by-step guide.
