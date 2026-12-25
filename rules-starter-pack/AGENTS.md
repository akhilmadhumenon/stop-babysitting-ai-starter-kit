# Universal Agent Rules (AGENTS.md)

> Cross-tool project memory compatible with Google Antigravity, Codex, OpenCode, and other agentic IDEs/CLIs.
> Place at the repository root.

## Operating Contract
1. **Read the spec first:** Treat `docs/spec.md`, API schemas, and existing tests as the source of truth.
2. **Plan before editing:** Map the affected modules across Logic, Storage, Error Handling, and Tests before applying multi-file changes.
3. **Respect scope limits:** Only edit folders explicitly named in the task. Leave public contracts, routes, and unrelated files untouched.

## Testable Engineering Rules
- **Precision:** Use whole integer minor units (e.g., cents/paise) for monetary values; never use floats for financial math.
- **Query Safety:** Use parameterized queries exclusively; never concatenate raw values into query strings.
- **Error Semantics:** Distinguish `400`/`422` (bad input) and `404` (missing entity) from `500` (unexpected server fault).
- **Test Integrity:** Add tests for new behavior; never remove or loosen assertions in existing tests.

## Permission Gates
- **Auto-allow:** Local file reads, test execution, linters, type checks, `git diff`.
- **Require Human Gate:** `git push`, destructive file commands (`rm`), dependency installation, network mutations, or credential changes.
