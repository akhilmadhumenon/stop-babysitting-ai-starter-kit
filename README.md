# Stop Babysitting AI — Starter Kit

**Architecting a Physical Control Plane with Logitech MX**  
*DevFest Vizag 2026 · By Akhil Menon*

> **Spec is the new prompt.** Plan before you generate, give your agents persistent memory, keep a human on the gate, and offload context-switching friction to physical hardware.

---

## Why This Kit Exists

AI coding agents multiply raw development throughput, but running 2–3 agents in parallel introduces a **babysitting tax**—constant tab-hopping, repetitive approvals, and broken flow state.

This starter kit gives you both halves of the solution:
1. **The Mental Model (Software Layer):** Concrete rules files, contracts, and 4-part prompt templates so agents stop guessing across VS Code, Cursor, Claude Code, and Google Antigravity.
2. **The Physical Control Plane (Hardware Layer):** Logitech **MX Master 4** (Actions Ring, MagSpeed, Haptics) and **MX Keypad** (3×3 dynamic LCD Mission Control) recipes plus a C# **Logi Actions SDK** bidirectional starter pattern.

---

## Choose Your Track

### Track A: Beginners (Start Here — 5 Minutes)
1. Open [`rules-starter-pack/`](./rules-starter-pack/) and copy the rules file for your tool into your project root:
   - **Claude Code:** `CLAUDE.md`
   - **Cursor:** `.cursor/rules/agent-contract.mdc`
   - **VS Code / GitHub Copilot:** `.github/copilot-instructions.md`
   - **Google Antigravity / Multi-tool:** `AGENTS.md`
2. Open [`prompts/01-map-before-edit.md`](./prompts/01-map-before-edit.md) to map your repo before making edits.
3. Use [`prompts/02-outcome-scope-limits.md`](./prompts/02-outcome-scope-limits.md) for every multi-file change.

### Track B: Working Professionals (Control Plane & SDK)
1. Configure your **MX Master 4 Actions Ring** using [`logi-mx-configs/actions-ring-ide-map.md`](./logi-mx-configs/actions-ring-ide-map.md) and [`logi-mx-configs/smart-actions-recipes.md`](./logi-mx-configs/smart-actions-recipes.md).
2. Set up your **MX Keypad 3×3 Mission Control** grid using [`logi-mx-configs/mx-keypad-3x3-layout.md`](./logi-mx-configs/mx-keypad-3x3-layout.md).
3. Explore the bidirectional C# plugin pattern and local agent hook bridge in [`logi-sdk-starter/`](./logi-sdk-starter/).

---

## Repository Structure

```text
stop-babysitting-ai-starter-kit/
├── README.md
├── .gitignore
├── rules-starter-pack/
│   ├── CLAUDE.md                        # Claude Code project memory
│   ├── AGENTS.md                        # Universal agent rules (Antigravity / Codex / CLI)
│   ├── .github/
│   │   └── copilot-instructions.md      # GitHub Copilot workspace rules
│   └── .cursor/
│       └── rules/
│           └── agent-contract.mdc       # Cursor modern .mdc rules file
├── prompts/
│   ├── 01-map-before-edit.md            # Codebase audit before editing
│   ├── 02-outcome-scope-limits.md       # 4-part multi-file refactor template
│   ├── 03-stack-trace-triage.md         # Actions Ring stack-trace triage prompt
│   └── 04-diff-and-rules-audit.md       # Diff review & rules verification prompt
├── logi-mx-configs/
│   ├── smart-actions-recipes.md         # Step-by-step Logi Options+ Smart Actions
│   ├── smart-actions-manifest.sample.json
│   ├── actions-ring-ide-map.md          # 6-slice IDE Actions Ring layout
│   └── mx-keypad-3x3-layout.md          # Watch / Act / Track 3x3 LCD grid
└── logi-sdk-starter/
    ├── README.md                        # 3-layer Control Plane architecture & SDK setup
    ├── BidirectionalAgentAction.cs      # C# / .NET Logi Actions SDK reference pattern
    └── agent-hook-example.sh            # CLI agent event hook -> local plugin bridge
```

---

## Core Workflow: The 5-Step Method

1. **Attach the contract and the code** — Never let the agent guess what "correct" means.
2. **Write the rules file once** — Every new chat reads it automatically.
3. **Ask for one outcome across layers** — Specify Outcome, Scope, Limits, and Check.
4. **Let the agent run the verification loop** — Auto-allow safe local reads/tests; gate risky commands.
5. **Read the diff, then keep it** — A green test run with an out-of-scope diff is still a bad change.

---

## Connect & Resources

- **All Session Links & Socials:** https://linktr.ee/akhilmadhumenon
- **Logi Options+ & Marketplace:** Install native plugins for VS Code, Cursor, Claude Code, and Google Antigravity directly inside Logi Options+.
- **DevFest Vizag 2026:** Stop by the Logitech booth to try the MX Master 4 & MX Keypad hands-on!
