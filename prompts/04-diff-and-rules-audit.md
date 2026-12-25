# Prompt 04: Diff & Rules Audit

Bind this to the **East slice** (`Audit vs. Rules`) of your IDE Actions Ring to have an agent double-check a hunk or PR diff against your `CLAUDE.md` / `AGENTS.md` / `.cursor/rules/`.

---

## Copy-Paste Prompt

```text
Review the selected diff against our project rules file and spec.
Flag any violations of:
1. Scope boundaries or unintended public API renames.
2. Floating-point money math or unparameterized queries.
3. Masked 4xx/404 errors returning 500.
4. Missing edge-case tests or weakened existing assertions.

Be concise—list only concrete issues with line references.
```
