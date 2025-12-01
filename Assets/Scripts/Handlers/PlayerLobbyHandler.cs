/*
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;
using TMPro;

namespace MulitplayerSTEAMWORKS
{
    public class PlayerLobbyHandler : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnReadyStatusChanged))]
        public bool isReady = false;
        
        public Button readyButton;
        
        public TextMeshProUGUI nameText;

      

        void Start()
        {
            readyButton.interactable = isLocalPlayer;
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            readyButton.interactable = true;
            isReady = false;
        }

    public override void OnStartClient()
    {
        base.OnStartClient();
        LobbyUIManager.Instance.RegisterPlayer(this);
    }

    [Command]
    void CmdSetReady()
    {
        isReady = !isReady;
        OnReadyStatusChanged(isReady, isReady); // This call is redundant but harmless
    }

    public void OnReadyButtonClicked()
    {
        CmdSetReady();
    }

    void SetSelectedButtonColor(Color color)
    {
        ColorBlock cb = readyButton.colors;
        cb.normalColor = color;
        cb.selectedColor = color;
        cb.disabledColor = color;
        readyButton.colors = cb;
    }
        void OnReadyStatusChanged(bool oldValue, bool newValue)
    {
        if (NetworkServer.active)
        {
           LobbyUIManager.Instance.CheckAllPlayersReady();
        }

        if (isReady)
        {
            SetSelectedButtonColor(Color.green);
        }
        else
        {
            SetSelectedButtonColor(Color.white);
        }
    }
    } 
}
*/
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;
using TMPro;

namespace MulitplayerSTEAMWORKS
{
    public class PlayerLobbyHandler : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnReadyStatusChanged))]
        public bool isReady = false;
        
        public Button readyButton;
        
        // 💡 FIX 1: Field to hold the name TextMeshProUGUI component
        // This MUST be assigned in the Inspector of the prefab!
        public TextMeshProUGUI nameText; 

        // 💡 FIX 2: Public property to allow LobbyUIManager to get the name text reference
        // This is a cleaner way for the LobbyUIManager to access the Text component.
        public TextMeshProUGUI playerNameDisplay { get { return nameText; } }

        void Start()
        {
            // readyButton.interactable is handled in OnStartLocalPlayer/OnStartClient now
            // We can remove the old line, but it's harmless if kept.
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            // Ensure the button is interactable only for the local player
            if (readyButton != null)
            {
                readyButton.interactable = true;
            }
            // isReady = false; // This is handled by SyncVar default or server authority
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            
            // Un-interactable for all clients initially, except the local one
            if (readyButton != null)
            {
                readyButton.interactable = false;
            }

            if (LobbyUIManager.Instance != null)
            {
                LobbyUIManager.Instance.RegisterPlayer(this);
            }
        }

        [Command]
        void CmdSetReady()
        {
            isReady = !isReady;
            // The hook (OnReadyStatusChanged) is automatically called by the SyncVar change,
            // so explicitly calling it here is not necessary.
        }

        public void OnReadyButtonClicked()
        {
            CmdSetReady();
        }

        void SetSelectedButtonColor(Color color)
        {
            if (readyButton == null) return;

            ColorBlock cb = readyButton.colors;
            cb.normalColor = color;
            cb.selectedColor = color;
            cb.disabledColor = color;
            readyButton.colors = cb;
        }
        
        void OnReadyStatusChanged(bool oldValue, bool newValue)
        {
            // Only the server needs to check ready statuses to enable the Play button
            if (NetworkServer.active && LobbyUIManager.Instance != null)
            {
                LobbyUIManager.Instance.CheckAllPlayersReady();
            }

            // All clients update the button color
            if (newValue)
            {
                SetSelectedButtonColor(Color.green);
            }
            else
            {
                SetSelectedButtonColor(Color.white);
            }
        }
    } 
}
