# Logi Actions SDK — Bidirectional Control Plane Starter

This folder contains a concise reference architecture for **working professionals** who want to build custom bidirectional plugins connecting local AI coding agents (Claude Code, Cursor, VS Code, Google Antigravity) to the **MX Keypad** and **MX Master 4**.

---

## 3-Layer Control Plane Architecture

```text
┌──────────────────────────────────────────────────────────┐
│ LAYER 01 · PHYSICAL I/O                                  │
│ MX Keypad (3×3 Dynamic LCDs) · MX Master 4 (Haptics/Ring)│
└──────────────────────────▲───────────────────────────────┘
                           │ Bidirectional (Presses ↑ / LCD + Haptics ↓)
┌──────────────────────────▼───────────────────────────────┐
│ LAYER 02 · LOGI PLUGIN SERVICE (C# / .NET Actions SDK)   │
│ PluginDynamicCommand · App-Aware Router · Haptic Trigger │
└──────────────────────────▲───────────────────────────────┘
                           │ Localhost HTTP / WebSocket / Named Pipe
┌──────────────────────────▼───────────────────────────────┐
│ LAYER 03 · AGENT RUNTIME                                 │
│ Antigravity · Claude Code Hooks · Cursor · VS Code       │
└──────────────────────────────────────────────────────────┘
```

---

## How the Bidirectional Loop Works

1. **Outbound (Hardware → Agent):**
   - You press **Allow Once** or **Stop** on the MX Keypad.
   - `RunCommand(string actionParameter)` fires inside your C# plugin.
   - The plugin dispatches an approval/abort signal to your local agent bridge and triggers a subtle **haptic tick** on the MX Master 4.
2. **Inbound (Agent → Hardware):**
   - Your CLI/IDE agent hits a lifecycle hook (`Thinking`, `NeedsApproval`, `Complete`).
   - The hook posts a lightweight JSON payload to the plugin's localhost listener (see `agent-hook-example.sh`).
   - The plugin updates its state dictionary, calls `this.ActionImageChanged(actionParameter)` to repaint the MX Keypad LCD key (**Orange → Green**), and fires a **double haptic pulse** on completion.

---

## Getting Started with the Official SDK

1. Install **Logi Options+** and **.NET 8 SDK**.
2. Clone the official Logitech **Actions SDK** templates and CLI tooling from Logitech's developer portal / GitHub.
3. Use [`BidirectionalAgentAction.cs`](./BidirectionalAgentAction.cs) as your reference pattern for dynamic LCD state rendering + haptic dispatch.
4. Wire [`agent-hook-example.sh`](./agent-hook-example.sh) into your Claude Code hooks or CLI wrapper scripts to push live status updates to your keypad.
