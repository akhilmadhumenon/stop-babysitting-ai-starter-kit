# MX Master 4 — Actions Ring Layout (IDE Profile)

**Design Principle:** The Actions Ring is *cursor-contextual and ephemeral*—it operates on whatever code, diff hunk, or stack trace you are pointing at right now, with zero eye travel.

---

## Recommended 6-Slice IDE Ring (VS Code / Cursor / Antigravity)

| Direction | Action Label | What It Does |
| :--- | :--- | :--- |
| **North** | `Triage Error` | Copies selected stack trace → opens agent → prompts root-cause analysis against spec. |
| **North-East** | `Spec + Plan` | Toggles Plan Mode and injects `@docs/spec.md` + 4-part prompt template. |
| **East** | `Audit vs Rules` | Sends selected diff hunk to agent to check against `CLAUDE.md` / `.cursor/rules/`. |
| **South** | `Reject Hunk` | Reverts current AI diff hunk or rolls back to previous checkpoint. |
| **South-West** | `Run Tests` | Runs file-scoped unit tests in integrated terminal. |
| **West** | `Accept Hunk` | Accepts/stages current hunk during rapid diff review. |

---

## Hardware Scroll & Haptics Setup (Logi Options+)
- **MagSpeed SmartShift:** Toggle **ON** so a crisp flick jumps through 3,000-line AI diffs or server logs at 1,000 lines/sec, then snaps back to line-by-line Ratchet precision.
- **Horizontal Thumbwheel:** Map to horizontal scroll for side-by-side Git diff tables or tab switching across agent panes.
- **Tactile Micro Feedback:** Enable haptic ticks on Smart Action dispatch and agent completion alerts so you *feel* state changes without tab-hopping.
