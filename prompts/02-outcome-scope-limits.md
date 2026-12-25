# Prompt 02: The 4-Part Multi-File Refactor Template

Every high-signal agent prompt defines four things: **Outcome**, **Scope**, **Limits**, and **Check**.

---

## Copy-Paste Template

```text
Read [spec file, e.g., @docs/spec.md].
Make [target behavior] match the spec across logic, storage, and error handling if they disagree.

- Scope: Only modify files inside [folders, e.g., src/ and tests/].
- Limits: Do NOT change [URLs, public function names, schema keys, or existing passing tests].
- Check: Run [test command, e.g., pytest / npm test] and show me the `git diff` summary.
```

## Diff Review Checklist (Human on the Gate)
Reject or ask for a narrower edit if the diff:
- Touches files outside the defined **Scope**.
- Renames a public function, route, or exported type.
- Deletes or weakens an existing test to force a green run.
