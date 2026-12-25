using System;
using System.Collections.Concurrent;

namespace StopBabysittingAI.LogiPlugin
{
    public enum AgentStatus
    {
        Idle,
        Thinking,       // Renders Orange LCD key
        NeedsApproval,  // Renders Amber/Flashing LCD key + Haptic Alert
        Complete        // Renders Green LCD key + Double Haptic Pulse
    }

    /// <summary>
    /// Illustrative Logi Actions SDK pattern (C# / .NET) demonstrating
    /// bidirectional communication between an AI Agent Runtime and Logitech MX hardware.
    /// Adapt base class namespaces to match your installed Logi Actions SDK template.
    /// </summary>
    public class BidirectionalAgentAction // : PluginDynamicCommand
    {
        private readonly ConcurrentDictionary<string, AgentStatus> _agentStates = new();

        /// <summary>
        /// OUTBOUND (Physical Press -> Agent Runtime):
        /// Triggered when the developer presses a key on the MX Keypad (e.g., "allow_once", "stop", "slot_1").
        /// </summary>
        public void RunCommand(string actionParameter)
        {
            switch (actionParameter)
            {
                case "allow_once":
                    SendToLocalAgentBridge("/gate/approve", new { scope = "once" });
                    TriggerHaptic("subtle_tick");
                    break;

                case "stop_agent":
                    SendToLocalAgentBridge("/gate/stop", new { force = true });
                    TriggerHaptic("sharp_stop");
                    break;

                default:
                    // Pressing an agent slot key focuses that specific IDE/terminal session
                    SendToLocalAgentBridge("/session/focus", new { slot = actionParameter });
                    break;
            }
        }

        /// <summary>
        /// INBOUND (Agent Runtime Hook -> MX Keypad LCD & MX Master 4 Haptics):
        /// Invoked by your localhost HTTP/WebSocket listener when an agent changes state.
        /// </summary>
        public void OnAgentStateChanged(string slotId, string projectName, AgentStatus newStatus)
        {
            _agentStates[slotId] = newStatus;

            // 1. Repaint the specific 3x3 LCD key on the MX Keypad
            NotifyActionImageChanged(slotId);

            // 2. Deliver eyes-free tactile feedback on MX Master 4
            if (newStatus == AgentStatus.NeedsApproval)
            {
                TriggerHaptic("attention_pulse");
            }
            else if (newStatus == AgentStatus.Complete)
            {
                TriggerHaptic("double_pulse");
            }

            Console.WriteLine($"[ControlPlane] Slot={slotId} Project={projectName} State={newStatus}");
        }

        /// <summary>
        /// Maps current agent state to LCD background color for dynamic key rendering.
        /// </summary>
        public string GetKeyColorHex(string slotId)
        {
            var status = _agentStates.GetValueOrDefault(slotId, AgentStatus.Idle);
            return status switch
            {
                AgentStatus.Thinking      => "#F97316", // Orange
                AgentStatus.NeedsApproval => "#EAB308", // Amber
                AgentStatus.Complete      => "#22C55E", // Green
                _                         => "#2563EB"  // Idle Blue
            };
        }

        // --- Stubbed SDK / Bridge hooks (wire to Logi Actions SDK & HttpClient) ---
        private void NotifyActionImageChanged(string actionParameter)
        {
            // In Logi Actions SDK: this.ActionImageChanged(actionParameter);
        }

        private void TriggerHaptic(string patternName)
        {
            // In Logi Actions SDK: dispatch haptic event to paired MX Master 4
        }

        private void SendToLocalAgentBridge(string endpoint, object payload)
        {
            // POST to http://127.0.0.1:47110{endpoint} (your local IDE extension / CLI daemon)
        }
    }
}
