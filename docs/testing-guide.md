# Testing Guide

## Run All Tests

```powershell
dotnet test ImageGen.slnx -c Release
```

## Coverage Focus

- `GenerationRequestValidator` — prompt length, aspect ratio enum, step range, seed non-negative.
- `StabilityAdapter` — endpoint routing (sd3 vs core), seed pass-through, error mapping (429, 402, 5xx), credits parsing.
- `GeminiAdapter` — aspect ratio fallback mapping, base64 decode + file save, error handling.
- `ImageFileHelper` — filename format, directory creation, byte fidelity.
- `GenerateImageUseCase` — validation rejection before HTTP, result delegation.
- `ProviderFactory` — env var case-insensitivity, unknown provider error, missing key error.

## Test Infrastructure

All HTTP responses are intercepted by `FakeHttpMessageHandler` — no real network calls are made. Use the factory methods:

- `FakeHttpMessageHandler.Json(body, status)` — returns a JSON string response.
- `FakeHttpMessageHandler.Bytes(bytes, status)` — returns raw bytes (for image responses).
- `FakeHttpMessageHandler.Error(status, body)` — returns an error response.

`HttpClientFactoryHelper.Create(handler)` wraps the handler in an `IHttpClientFactory` via NSubstitute.

## Adding Tests

Place new test classes under:

- `ImageGen.Tests/Unit/` — for isolated unit tests (validators, adapters, use cases, helpers).
- `ImageGen.Tests/Integration/` — for tests that wire up multiple components (ProviderFactory, DI).

Never hit the real Stability AI or Gemini APIs from tests.
