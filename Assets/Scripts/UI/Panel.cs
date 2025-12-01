using UnityEngine;

namespace MulitplayerSTEAMWORKS
{
    // The Panel class MUST inherit from MonoBehaviour because it is used as a component
    // on a GameObject (typically the parent of a UI Canvas) to be managed by PanelSwapper.
    public class Panel : MonoBehaviour
    {
        // This variable allows the PanelSwapper to identify this specific panel.
        // It will be set in the Unity Inspector (e.g., "MainMenu", "HostLobby").
        public string PanelName;
    }
}