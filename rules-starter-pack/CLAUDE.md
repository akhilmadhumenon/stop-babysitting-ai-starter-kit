# Project Rules (CLAUDE.md)

> Drop this file into the root of your repository. Claude Code reads it automatically at the start of every session.
> Customize the concrete values (units, status codes, folders, commands) to match your project.

## 1. Contract First
- Always read the project specification (e.g., `docs/spec.md`, `README.md`, API schema, or failing test) before editing code.
- If the existing implementation disagrees with the spec, follow the spec and flag the discrepancy.
- Ask for or output a brief plan before modifying more than 2 files.

## 2. Scope & Boundaries
- Only modify files inside `src/` and `tests/` unless explicitly authorized.
- Do NOT rename public API endpoints, exported function signatures, CLI flags, or database columns without approval.
- Do NOT delete, skip, or weaken existing tests to make the test suite pass.

## 3. Logic, Storage & Error Conventions
- **Numbers & Money:** Use integer minor units (paise/cents) for currency calculations. Never rely on floating-point rounding for splits; follow the remainder rule defined in the spec.
- **Storage:** Always use parameterized queries. Never interpolate user input directly into SQL or query strings.
- **HTTP & Errors:** Return `4xx` (`400`/`422`) for invalid client input and `404` for missing records. Never swallow validation or not-found errors inside a catch-all `500`.

## 4. Verification Loop & Permission Gates
- **Safe to run automatically:** Reading files, searching the repo, running unit tests, running linters, inspecting `git diff` and `git status`.
- **Must ask human approval first:** `git push`, deleting files, installing new packages/dependencies, running database migrations, or editing `.env` / CI-CD workflows.
- Before concluding any task, run the test suite and present a concise summary of `git diff`.
