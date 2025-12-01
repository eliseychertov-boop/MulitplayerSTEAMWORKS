using System.Collections.Generic;
using UnityEngine;
using Mirror;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using Steamworks;

namespace MulitplayerSTEAMWORKS
{
    public class LobbyUIManager : NetworkBehaviour
    {
        public static LobbyUIManager Instance;
        public Transform playerListParent;
        public List<TextMeshProUGUI> playerNameTexts = new List<TextMeshProUGUI>();
        public List<PlayerLobbyHandler> playerLobbyHandlers = new List<PlayerLobbyHandler>();
        public Button playGameButton;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        void Start()
        {
            playGameButton.interactable = false;
        }

        public void UpdatePlayerLobbyUI()
        {
            playerNameTexts.Clear();
            playerLobbyHandlers.Clear();

            // --- Robust Host/Lobby Retrieval ---
            if (SteamLobby.Instance == null || SteamLobby.Instance.lobbyID == CSteamID.Nil.m_SteamID)
            {
                Debug.LogError("SteamLobby instance or Lobby ID is not set. Cannot update UI.");
                return;
            }
            var lobby = new CSteamID(SteamLobby.Instance.lobbyID);
            int memberCount = SteamMatchmaking.GetNumLobbyMembers(lobby);

            string hostAddressData = SteamMatchmaking.GetLobbyData(lobby, "HostAddress");
            CSteamID hostID = CSteamID.Nil; 
            
            // Using TryParse for safety (prevents crash on ulong.Parse)
            if (!string.IsNullOrEmpty(hostAddressData) && ulong.TryParse(hostAddressData, out ulong hostAddressUlong))
            {
                hostID = new CSteamID(hostAddressUlong);
            }
            else
            {
                Debug.LogError("Failed to retrieve or parse 'HostAddress'. Is it set in SteamLobby?");
                return; 
            }
            
            List<CSteamID> orderedMembers = new List<CSteamID>();

            if (memberCount == 0)
            {
                Debug.LogWarning("Lobby has no members.. retrying...");
                StartCoroutine(RetryUpdate(0.5f)); 
                return;
            }

            orderedMembers.Add(hostID);

            for (int i = 0; i < memberCount; i++)
            {
                CSteamID memberID = SteamMatchmaking.GetLobbyMemberByIndex(lobby, i);
                if (memberID != hostID && memberID != CSteamID.Nil)
                {
                    orderedMembers.Add(memberID);
                }
            }
            // ------------------------------------

            int j = 0;
            bool nameRequiresUpdate = false; 

            foreach (var member in orderedMembers)
            {
                if (j >= playerListParent.childCount)
                {
                    Debug.LogError($"UI slot index {j} is out of bounds. Check Player List Parent.");
                    break; 
                }

                Transform playerSlot = playerListParent.GetChild(j);
                
                // --- FIX: Get PlayerLobbyHandler first ---
                PlayerLobbyHandler playerLobbyHandler = playerSlot.GetComponent<PlayerLobbyHandler>();

                // --- FIX: Get TextMeshProUGUI directly from the Handler's public property ---
                TextMeshProUGUI txtMesh = (playerLobbyHandler != null) ? playerLobbyHandler.playerNameDisplay : null;
                
                // 🛑 CRITICAL NULL CHECK 🛑
                if (txtMesh != null && playerLobbyHandler != null)
                {
                    playerLobbyHandlers.Add(playerLobbyHandler);
                    playerNameTexts.Add(txtMesh);

                    string playerName = SteamFriends.GetFriendPersonaName(member);

                    // Name Validation and Retry Logic
                    if (playerName == "Player Name" || string.IsNullOrEmpty(playerName))
                    {
                        txtMesh.text = $"Loading Name ({member.m_SteamID})..."; 
                        nameRequiresUpdate = true; 
                    }
                    else
                    {
                        // Success: The name 'rochertov' will be set here.
                        txtMesh.text = playerName;
                    }
                }
                else
                {
                     // Log error if a component is missing
                     Debug.LogError($"Player Slot UI Error at index {j}. Is PlayerLobbyHandler on the root? Is its 'Name Text' field assigned in the Inspector?");
                }
                
                j++;
            }

            // Conditional Retry AFTER the loop
            if (nameRequiresUpdate)
            {
                StartCoroutine(RetryUpdate(1f));
            }
        }
        
        public void OnPlayButtonClicked()
        {       
            if (NetworkServer.active)
            {
                NetworkManager.singleton.ServerChangeScene("GameplayScene");
            }
        }

        public void RegisterPlayer(PlayerLobbyHandler player)
        {
            player.transform.SetParent(playerListParent, false);
            UpdatePlayerLobbyUI();
        }

        [Server]
        public void CheckAllPlayersReady()
        {
            foreach (var player in playerLobbyHandlers)
            {
                if (!player.isReady)
                {
                    RpcSetPlayButtonInteractable(false);
                    return;
                }
            }
            RpcSetPlayButtonInteractable(true);
        }

        [ClientRpc]
        void RpcSetPlayButtonInteractable(bool truthStatus)
        {
            playGameButton.interactable = truthStatus;
        }

        // --- FIX: Corrected parameterized RetryUpdate to match calls ---
        private IEnumerator RetryUpdate(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            Debug.Log($"Retrying UI update after {waitTime} seconds to fetch Steam names.");
            UpdatePlayerLobbyUI();
        }
        
        // Removed the old non-parameterized RetryUpdate that was causing the red highlight
        /*
        private IEnumerator RetryUpdate()
        {
            yield return new WaitForSeconds(1f);
            UpdatePlayerLobbyUI();
        }
        */
    }
}