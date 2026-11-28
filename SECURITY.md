# Security Policy

## What the patcher does

- **Small network surface:** patching runs offline. The patcher contacts `api.github.com` and `github.com` only to check for, or download, a newer release of this repository. It collects no telemetry and no account credentials.
- **No runtime injection:** it only changes localization and configuration files, and only while the game is closed.
- **Verified writes:** every file it writes is checked against its expected SHA-256 digest, and the original is backed up first.

## Reporting a vulnerability

If you find a file-handling bug, a recovery flaw or another security issue, please open a private security advisory on this repository (**Security → Report a vulnerability**) with steps to reproduce. Please do not post exploit details in a public issue.
