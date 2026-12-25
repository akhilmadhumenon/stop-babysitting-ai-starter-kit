# Prompt 01: Map Before You Edit

Use this prompt at the start of a task to verify that your agent actually sees the right codebase context before it touches a single line of code.

---

## Copy-Paste Prompt

```text
Read @docs/spec.md and the source folder (@src/).
List:
1. Each module and its responsibility.
2. Where logic, storage, error handling, and tests live.
3. Any parts of the current code that disagree with the spec.

Do NOT edit any files yet.
```

## Verification Check
- Compare the agent's list against your repo.
- If it missed a critical file, pin that file explicitly (`@path/to/file` or `#file`) and ask it to update the map before proceeding.
