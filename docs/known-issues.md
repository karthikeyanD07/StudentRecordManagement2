# Known issues and remaining verification

1. IIS Express launch and browser deep-link behavior have not yet been executed/verified on the target Visual Studio installation.
2. The Selenium E2E project compiles, but its four browser workflows have not been run. Use dedicated synthetic test accounts and all seven `E2E_*` environment variables; never use production accounts.
3. Integration tests use EF Core InMemory for isolated persistence/model checks. They do not replace a full SQL Server relational integration suite, although the initial migration was applied successfully to the user's LocalDB database.
4. Teacher edit uses native browser prompts for a compact assignment UI; a dedicated accessible edit form would be a future UX improvement.
5. API controllers coordinate EF Core operations directly rather than delegating to dedicated application use-case services/repositories. This is a maintainability trade-off to revisit if the domain grows.
6. Local rate limiting uses in-process limiter state. Multi-instance deployment requires a shared/distributed rate limiter. Expired revoked-session rows also need an operational cleanup policy.
7. The initial Teacher bootstrap endpoint is key-protected and one-time. Remove `Bootstrap:Key` immediately after first Teacher provisioning; do not expose the bootstrap key or endpoint to an untrusted network.
