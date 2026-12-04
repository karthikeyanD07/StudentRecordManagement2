# Security decisions and review

| Control | Implementation |
|---|---|
| Passwords | ASP.NET Core `PasswordHasher<UserAccount>`; adaptive salted hash |
| JWT | HS256, issuer/audience/signature/lifetime validation; 20-minute expiry |
| Role | Server assigned; database role checked against claim on each authenticated request |
| Ownership | Student `/me` query is constrained by validated `sub` |
| Logout | Token `jti` persisted in RevokedSessions and checked during token validation |
| Invitations | 256-bit random code, SHA-256 hash only, 48-hour expiry, one-use, revocable |
| Invitation consume | Serializable DB transaction, unique hash index |
| Login/register/bootstrap throttling | Fixed-window per endpoint; production reverse proxy/IP policy should be reviewed |
| Secrets | user-secrets/environment; no production values in appsettings |
| Errors | safe client messages; no stack traces or SQL details; 429 responses use ProblemDetails |
| Headers | nosniff, frame deny, referrer policy, restrictive CSP, correlation ID |
| Transport | HTTPS redirection; local developer certificate |
| Frontend token | sessionStorage, intentionally session-scoped to satisfy bearer header contract |

Threats reviewed: student IDOR, student-to-teacher escalation, role tampering, invitation replay, duplicate normalized email/student number, inactive accounts, token replay after logout, over-posting, and orphaned identity deletion.

Residual risks: rate limiter is process-local and based on direct remote IP; deploy behind a correctly configured trusted proxy or use a distributed limiter for multi-instance deployment. `sessionStorage` remains readable to same-origin JavaScript; maintain CSP, avoid unsafe HTML, and consider a cookie/BFF design only if the assignment bearer-header expectation is changed explicitly. Bootstrap key must be removed after provisioning and never exposed publicly.
