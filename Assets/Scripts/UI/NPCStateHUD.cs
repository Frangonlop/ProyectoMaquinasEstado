using UnityEngine;

namespace NPCFSM
{
    /// <summary>HUD sencillo sin necesidad de configurar Canvas ni TextMeshPro.</summary>
    public class NPCStateHUD : MonoBehaviour
    {
        [SerializeField] private NPCController npc;

        private void OnGUI()
        {
            if (npc == null) return;

            GUI.Box(new Rect(12, 12, 255, 92), "DEMO NPC - FSM 2D");
            GUI.Label(new Rect(25, 42, 230, 22), "Estado actual: " + npc.CurrentState);
            GUI.Label(new Rect(25, 65, 230, 22), "Mover jugador: WASD / Flechas");
        }
    }
}
