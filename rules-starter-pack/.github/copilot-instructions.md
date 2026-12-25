# GitHub Copilot Workspace Instructions

> Place this file at `.github/copilot-instructions.md` in your repository.

## Context & Planning
- Always inspect the workspace spec (`docs/spec.md` or `README.md`) and relevant test files before generating multi-file edits.
- When fixing a bug, check all affected layers: **Logic**, **Storage**, **Error Handling**, and **Tests**.

## Non-Negotiable Rules
1. Keep changes strictly within the requested folders and modules.
2. Do not rename exported functions, public API routes, or schema keys unless asked.
3. Use integer minor units for currency/money calculations—avoid floating-point rounding drift.
4. Use parameterized queries for all database reads and writes.
5. Return explicit `4xx` / `404` status codes instead of masking errors with a generic `500`.
6. Never delete or bypass an existing test to make a check pass.

## Verification
- After edits, run the project's test and lint commands in the integrated terminal and summarize the diff for review.
