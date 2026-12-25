#!/usr/bin/env bash
# Example lifecycle hook script for terminal-native agents (e.g., Claude Code hooks / CLI wrappers)
# Pushes live state transitions to your local Logi Actions SDK plugin listener.
#
# Usage:
#   ./agent-hook-example.sh slot_1 splitwise-app Thinking
#   ./agent-hook-example.sh slot_1 splitwise-app Complete

SLOT_ID="${1:-slot_1}"
PROJECT_NAME="${2:-$(basename "$PWD")}"
AGENT_STATE="${3:-Complete}"
CONTROL_PLANE_URL="${LOGI_CONTROL_PLANE_URL:-http://127.0.0.1:47110/agent/state}"

curl -sS -X POST "$CONTROL_PLANE_URL"   -H "Content-Type: application/json"   -d "{"slotId":"${SLOT_ID}","project":"${PROJECT_NAME}","state":"${AGENT_STATE}"}"   >/dev/null 2>&1 || true
