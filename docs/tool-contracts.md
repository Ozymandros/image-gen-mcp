# MCP Tool Contracts

The ImageGen MCP Server exposes three tools, all defined as static methods in `ImageGen.Application/Tools/ImageGenTools.cs` and decorated with `[McpServerTool]` and `[Description]`.

## `image_gen_generate`

Generates an image from a text prompt using the active provider and saves it to disk.

**Parameters**

| Name | Type | Required | Default | Constraints |
|------|------|----------|---------|-------------|
| `prompt` | string | ✅ | — | 1–2000 characters |
| `aspect_ratio` | string | | `"1:1"` | One of: `1:1`, `16:9`, `9:16`, `4:3`, `3:4`, `2:3`, `3:2`, `21:9`, `9:21`, `4:5`, `5:4` |
| `steps` | int | | `30` | 1–150 |
| `seed` | int? | | null | ≥ 0 |
| `model` | string? | | null | Provider-specific model name |

**Returns**

A human-readable string containing the absolute path of the saved image file, the provider used, and the model used. Example:

```
Image generated successfully.
File: C:\images\stability_20260101-120000-123.png
Provider: stability
Model: sd3-large
```

**Errors**

- `ValidationException` — prompt too long, invalid aspect ratio, steps out of range, or negative seed.
- `RateLimitExceededException` — provider returned HTTP 429.
- `InsufficientCreditsException` — provider returned HTTP 402.
- `DomainException` — any other provider error.

---

## `image_gen_get_credits`

Returns the remaining credits for the active provider.

**Parameters**

None.

**Returns**

A human-readable string with the provider name and credit balance. For Stability AI this is a decimal credit count; for Gemini it returns a note explaining no credit endpoint is available.

Example (Stability AI):
```
Provider: stability
Credits: 1234.56 credits
```

Example (Gemini):
```
Provider: gemini
Credits: N/A
Note: Gemini Imagen does not expose a credit balance endpoint.
```

---

## `image_gen_info`

Returns metadata about the running server: active provider, supported models, and output directory.

**Parameters**

None.

**Returns**

A human-readable string. Example:

```
ImageGen MCP Server
Active provider: stability (Stability AI)
Supported models: sd3-large, core
Output directory: C:\images
```
