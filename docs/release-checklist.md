# Release Checklist

Use this checklist before creating a version tag (`vX.Y.Z`).

## Quality gates

- [ ] `dotnet build ImageGen.slnx -c Release`
- [ ] `dotnet test ImageGen.slnx -c Release`
- [ ] Verify no new diagnostics in edited files
- [ ] Confirm stdio startup behavior (no protocol noise on stdout)
- [ ] Smoke-test both providers: `IMAGE_PROVIDER=stability` and `IMAGE_PROVIDER=gemini`

## Packaging

- [ ] Docker image builds from `Dockerfile` (`docker build -t imagegen-mcp:local .`)
- [ ] Release notes drafted from `CHANGELOG.md`

## Publish

- [ ] Create and push tag `vX.Y.Z`
- [ ] Verify `build` workflow succeeded on the tag
- [ ] Verify container workflow pushed GHCR image (`ghcr.io/<owner>/imagegen-mcp:<tag>`)
- [ ] Smoke-test Docker image with each provider on a clean environment
