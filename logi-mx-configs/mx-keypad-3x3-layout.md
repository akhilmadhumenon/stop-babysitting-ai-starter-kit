# MX Keypad — 3×3 Bidirectional Mission Control

**Design Principle:** The MX Keypad is *persistent peripheral Mission Control*—always-on agent state, live quotas, and 1-press permission gates so you never leave your active editor.

---

## Page 1: Parallel Agent Mission Control (IDE Profile)

| Row | Key 1 (Left) | Key 2 (Center) | Key 3 (Right) |
| :--- | :--- | :--- | :--- |
| **Row 1: WATCH** *(Live Slots)* | **Agent 1: Backend**<br>`Orange: Thinking` → `Green: Done` | **Agent 2: Frontend**<br>`Alert: Needs Approval` | **Agent 3: Tests**<br>`Live Pass / Fail` |
| **Row 2: ACT** *(Human Gates)* | **Allow Once**<br>Approve next command without switching tabs | **Stop / Halt**<br>Kill runaway or out-of-scope edits instantly | **Show `git diff`**<br>Jump straight to diff review |
| **Row 3: TRACK** *(Telemetry)* | **Context Gauge**<br>Live context window fill `%` | **Quota (5h / 7d)**<br>Remaining model token budget | **Refresh Sync**<br>Force-sync all IDE agent keys |

*Pressing any key in **Row 1** focuses that specific agent window/session. Pressing **Allow Once** unblocks a waiting agent while your cursor stays in your current file.*

---

## App-Aware Auto-Switching Profiles

Configure Logi Options+ to swap the entire 3×3 grid automatically based on your active foreground window:

1. **VS Code / Cursor / Antigravity:** Parallel Agent Mission Control *(grid above)*
2. **Terminal / Docker:** `Docker Up/Down`, `DB Migrate`, `Tail Logs`, `Flush Cache`, `Kill Port`, `Git Status`
3. **Zoom / Google Meet:** `Mic Mute`, `Camera`, `Screen Share`, `Raise Hand`, `Leave Call`, `DND Toggle`
4. **Figma / Browser:** `Inspect`, `Copy Spec`, `Ticket -> Branch`, `DevTools`, `Hard Reload`
