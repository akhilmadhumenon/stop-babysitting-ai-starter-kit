# Logi Options+ Smart Actions Recipes (Developer Edition)

Build these directly in **Logi Options+ → Smart Actions → + Create**, or export your own `.json` backups from Logi Options+ and store them in this folder to share with your team.

---

## Recipe 1: Zero-Friction Stack-Trace Triage
**Best Trigger:** MX Master 4 → Actions Ring (North Slice)  
**Problem Solved:** Highlighting an error in Terminal/Sentry/Browser and manually copy-pasting it into your Agent IDE with a root-cause prompt.

| Step | Action Type | Configuration |
| :--- | :--- | :--- |
| 1 | Keystroke | `Cmd + C` (macOS) / `Ctrl + C` (Windows) |
| 2 | Delay | `0.5s` |
| 3 | Application | Focus `Cursor` / `VS Code` / `Antigravity` |
| 4 | Delay | `0.5s` |
| 5 | Keystroke | New Agent Chat shortcut (e.g., `Cmd + L` or `Cmd + I`) |
| 6 | Text | Paste text from `prompts/03-stack-trace-triage.md` |
| 7 | Keystroke | `Cmd + V` / `Ctrl + V` |
| 8 | Keystroke | `Enter` |
| 9 | Haptic Feedback | **MX Master 4 — Subtle Tick** (confirms dispatch) |

---

## Recipe 2: Spec + Plan Mode Injector
**Best Trigger:** MX Master 4 → Actions Ring (North-East Slice)  
**Problem Solved:** Forgetting to attach the spec or switch to Plan Mode before running a multi-file refactor.

| Step | Action Type | Configuration |
| :--- | :--- | :--- |
| 1 | Keystroke | `Shift + Tab` *(enters Plan Mode in Claude Code)* |
| 2 | Delay | `0.3s` |
| 3 | Text | `Read @docs/spec.md. Map affected files across logic, storage, and errors. Outcome: ` |
| 4 | Haptic Feedback | **MX Master 4 — Subtle Tick** |

---

## Recipe 3: Parallel Agent Scaffold & Test Run
**Best Trigger:** MX Keypad → Custom Action Key  
**Problem Solved:** Launching your dev environment, spinning up the test watcher, and focusing your Agent IDE in 1 press.

| Step | Action Type | Configuration |
| :--- | :--- | :--- |
| 1 | Application | Focus IDE (`VS Code` / `Cursor` / `Antigravity`) |
| 2 | Keystroke | ``Ctrl + ` `` *(Toggle Integrated Terminal)* |
| 3 | Delay | `0.4s` |
| 4 | Text | `git status && npm test` *(or `pytest`)* |
| 5 | Keystroke | `Enter` |
| 6 | Haptic Feedback | **MX Master 4 — Confirmation Pulse** |

---

## Recipe 4: Spec-to-Branch Bridge (Browser → IDE)
**Best Trigger:** MX Master 4 → Actions Ring (East Slice, Browser Profile)  
**Problem Solved:** Turning acceptance criteria from Jira, GitHub Issues, or OpenAPI docs into a new feature branch and failing test skeleton.

| Step | Action Type | Configuration |
| :--- | :--- | :--- |
| 1 | Keystroke | `Cmd + C` / `Ctrl + C` |
| 2 | Delay | `0.5s` |
| 3 | Application | Focus Agent IDE |
| 4 | Keystroke | Open Agent Chat |
| 5 | Text | `Create a new git feature branch and write failing tests first based on these acceptance criteria: ` |
| 6 | Keystroke | `Cmd + V` / `Ctrl + V` |
| 7 | Keystroke | `Enter` |
