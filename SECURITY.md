# Security Policy

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 0.2.x   | ✅ Active          |
| 0.1.x   | ⚠️ Critical fixes  |
| < 0.1   | ❌ End of life     |

## Reporting a Vulnerability

We take security seriously. If you discover a security vulnerability in DDDJNet, please report it **privately** to avoid public disclosure before a fix is available.

### How to report

**Email:** security@dddjnet.com (PGP key: https://dddjnet.com/.well-known/pgp-key.asc)

Please include:
1. Description of the vulnerability
2. Steps to reproduce
3. Affected versions
4. Potential impact
5. Suggested fix (optional)

### What to expect

| Step | Time |
|------|------|
| Acknowledgement | within 48 hours |
| Initial assessment | within 7 days |
| Fix & disclosure | coordinated with reporter |

### Disclosure policy

- We follow [coordinated disclosure](https://en.wikipedia.org/wiki/Coordinated_vulnerability_disclosure).
- We will credit you in the fix release notes (unless you prefer to stay anonymous).
- We will publish a CVE if the issue is significant.

## Security Best Practices for Users

- Always run the latest patch version.
- Don't expose `/metrics` and `/health/*` endpoints to the public internet — they leak infrastructure info.
- Use environment variables or a secret manager (e.g. HashiCorp Vault, Azure Key Vault) for connection strings.
- Enable HTTPS termination at your API gateway (YARP, Nginx, Traefik, K8s Ingress).
- For service-to-service auth, use JWT signed with strong keys (≥ 256 bits).
- Rotate database credentials regularly.

## Security Features in DDDJNet

- ✅ All user input is validated via FluentValidation.
- ✅ SQL injection safe: all database access goes through EF Core parameterised queries.
- ✅ No reflection-based serialization (uses System.Text.Json source generators).
- ✅ Strongly-typed IDs prevent IDOR vulnerabilities.
- ✅ Health checks do not leak sensitive information by default.

## Acknowledgements

We thank the following security researchers for responsible disclosure:

<!-- Add reporters as vulnerabilities are responsibly disclosed -->

---

_Last updated: 2026-08_
