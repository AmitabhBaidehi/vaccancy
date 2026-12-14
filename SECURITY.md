# Security Policy

## Reporting a Vulnerability
If you discover a security vulnerability in this repository, please **do not** open a public GitHub issue. Contact the repository maintainer directly with:
- A description of the vulnerability and affected files.
- Steps to reproduce.
- Any suggested remediation.

## Credential & Secret Management
- Never commit `Web.config`, connection strings with passwords, or SMS gateway credentials.
- Use `Web.config.example` as a template for local and production deployments.
- Any credentials previously committed to Git history must be treated as compromised and rotated immediately.
