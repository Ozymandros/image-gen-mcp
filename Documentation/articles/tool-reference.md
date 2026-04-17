# Tool Reference

All tools are exposed under the `image-gen-mcp` MCP server name.
They are provider-agnostic: the backend is selected via `IMAGE_PROVIDER` at server startup.

---

## `image_gen_generate`

Generates an image from a text prompt and saves it to `IMAGE_OUTPUT_DIR`.

### Parameters

| Name | Type | Required | Default | Description |
|------|------|----------|---------|-------------|
| `prompt` | string | ✅ | — | Text description of the desired image (max 2000 chars) |
| `aspect_ratio` | string | | `"1:1"` | Target aspect ratio. See supported values below |
| `steps` | int | | `30` | Diffusion steps (1–150). Higher = more detail, slower |
| `seed` | int | | random | Deterministic seed for reproducibility |
| `model` | string | | provider default | Provider-specific model name override |

**Supported aspect ratios:** `1:1`, `16:9`, `9:16`, `4:3`, `3:4`, `2:3`, `3:2`, `21:9`, `9:21`, `4:5`, `5:4`

> Ratios not natively supported by the active provider are mapped to the closest equivalent.
> For example, Gemini Imagen does not support `2:3` — it is mapped to `3:4`.

### Response (success)

```
Image generated successfully.
Provider : stability
Model    : sd3-large
Seed     : 42
Format   : png
File     : C:\images\stability_20250417-143021-123_s42.png
```

### Response (error)

```
Error: [stability] Rate limit exceeded. Too many requests.
```

---

## `image_gen_get_credits`

Returns the remaining credit balance for the active provider.

### Parameters

None.

### Response (Stability AI)

```
Provider : stability
Credits  : 234.50 credits
```

### Response (Gemini)

```
Provider : gemini
Credits  : N/A
Note     : Gemini is billed per request via Google Cloud. No credit balance endpoint is available.
```

---

## `image_gen_info`

Returns metadata about the active provider and its supported models.

### Parameters

None.

### Response

```
Active provider : Stability AI (stability)
Supported models: sd3-large, sd3-large-turbo, sd3-medium, core
Output directory: C:\images
```
