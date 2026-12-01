using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class CenterRPChatController : MonoBehaviour
{
    [Header("Center Chat UI")]
    [SerializeField] private GameObject centerChatPanel;
    [SerializeField] private ScrollRect chatScrollRect;
    [SerializeField] private TextMeshProUGUI chatLogText;
    [SerializeField] private TMP_InputField playerInputField;
    [SerializeField] private Button sendButton;
    [SerializeField] private Button leaveConversationButton;

    [Header("Stage Portraits")]
    [SerializeField] private CharacterIdleSway playerPortraitSway;
    [SerializeField] private CharacterIdleSway npcPortraitSway;
    
    [Header("NPC Data")]
    [SerializeField] private OtherWardrobeDatabaseSO otherWardrobeDatabaseSo;
    [SerializeField] private NonPlayerPaperDollLayerGroup nonPlayerPaperDollLayerGroup;
    [SerializeField] private NonPlayerPortraitLoader  nonPlayerPortraitLoader;
    
    [Header("Choice Buttons")]
    [SerializeField] private Transform choiceButtonContainer;
    [SerializeField] private Button choiceButtonPrefab;

    [Header("Local LLM (Ollama) Settings")]
    [SerializeField] private string apiUrl = "http://localhost:11434/api/chat";
    [SerializeField] private string modelName = "llama3.2";

    private RPCharacterSO _activeNPC;
    private List<ChatMessage> _history = new List<ChatMessage>();
    private bool _isWaitingForAI;

    [Serializable]
    private class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    private class OllamaRequest
    {
        public string model;
        public List<ChatMessage> messages;
        public bool stream = false;
    }

    [Serializable]
    private class OllamaResponse
    {
        public ChatMessage message;
    }

    private void Start()
    {
        sendButton.onClick.AddListener(OnSendClicked);
        
        if (leaveConversationButton != null)
        {
            leaveConversationButton.onClick.AddListener(CloseChat);
        }
        GenerateNonPlayerForApproach();
    }

    private void Update()
    {
        if (!centerChatPanel.activeSelf || _isWaitingForAI) return;

        // Allow pressing Enter (without Shift) to send the RP message
        bool enterPressed = Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame);
        bool shiftHeld = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;

        if (enterPressed && !shiftHeld && playerInputField.isFocused)
        {
            OnSendClicked();
        }
    }

    public void GenerateNonPlayerForApproach()
    {  
        var nonPlayer1 = RPCharacterData.GenerateRandomCharacter();
        var nonPlayer2 = RPCharacterData.GenerateRandomCharacter();
        var nonPlayer3 = RPCharacterData.GenerateRandomCharacter();
        
        GenerateNonPlayerSprites(nonPlayer1);
        GenerateNonPlayerSprites(nonPlayer2);
        GenerateNonPlayerSprites(nonPlayer3);

        DisplayChoices(nonPlayer1);
        DisplayChoices(nonPlayer2);
        DisplayChoices(nonPlayer3);
    }

    public void GenerateNonPlayerSprites(RPCharacterSO npc)
    {
        if (npc.characterRace == RPCharacterData.CharacterRaces.Human)
        {
            npc.bodySprite = otherWardrobeDatabaseSo.humanBodyVariants[0];
            npc.outfitSprite = otherWardrobeDatabaseSo.humanOuterwearVariants[0];
        }

        if (npc.characterRace == RPCharacterData.CharacterRaces.Orc)
        {
            npc.bodySprite = otherWardrobeDatabaseSo.orcBodyVariants[0];
            npc.outfitSprite = otherWardrobeDatabaseSo.humanOuterwearVariants[0];
        }

        if (npc.characterRace == RPCharacterData.CharacterRaces.Elf)
        {
            npc.bodySprite = otherWardrobeDatabaseSo.elfBodyVariants[0];
            npc.outfitSprite = otherWardrobeDatabaseSo.elfOuterwearVariants[0];
        }
    }
    
    private void DisplayChoices(RPCharacterSO npc)
    {
        if (choiceButtonContainer == null || choiceButtonPrefab == null) return;
        
        Button btn = Instantiate(choiceButtonPrefab, choiceButtonContainer);
        btn.GetComponentInChildren<TextMeshProUGUI>().text = npc.titleOrVibe;

        btn.onClick.AddListener(() =>
        {
            StartRPWithNPC(npc, CharacterCreatorController.CurrentPlayerProfile);
        });

    }

    /// <summary>
    /// Call this when the player clicks "Approach" on an NPC in the hub.
    /// </summary>
    public void StartRPWithNPC(RPCharacterSO npc, PlayerCharacterProfile player)
    {
        _activeNPC = npc;
        _history.Clear();
        chatLogText.text = "";
        centerChatPanel.SetActive(true);
        choiceButtonContainer.gameObject.SetActive(false);
        otherWardrobeDatabaseSo.ApplyProfileToNPC(npc, nonPlayerPaperDollLayerGroup);

        // Seed the LLM with both the NPC's persona/ambient quirk and the Player's custom appearance
        string systemPrompt = $@"
You are roleplaying as {npc.characterName} ({npc.titleOrVibe}) in a gritty low-fantasy sword-and-sorcery setting inspired by Robert E. Howard's Hyborian Age.
Right before the player walked up to you, you were doing this: {npc.ambientHook}

Your character details & secret quirks:
{npc.llmSystemPersona}

The character approaching you is {player.characterName} ({player.titleOrClass}).
Their visible appearance: {player.appearanceAndVibe}

Roleplay rules:
- Write in third-person present tense using *asterisks for physical actions/body language* and ""quotation marks"" for spoken words.
- Keep responses to 2-4 sentences so it feels like natural back-and-forth MMO text RP.
- React naturally to the player's unusual high-fantasy attire or demeanor if appropriate.
- Never write actions or dialogue for the player's character.";

        _history.Add(new ChatMessage { role = "system", content = systemPrompt });

        // Display the ambient observation as the opening line in the center chat log
        AppendMessage(npc.characterName, npc.ambientHook, "#D88C8C");
        playerInputField.ActivateInputField();
    }

    public void CloseChat()
    {
        StopAllCoroutines();
        _isWaitingForAI = false;
        centerChatPanel.SetActive(false);
        choiceButtonContainer.gameObject.SetActive(false);
        GenerateNonPlayerForApproach();
    }

    public void OnSendClicked()
    {
        if (_isWaitingForAI || _activeNPC == null) return;

        string rawText = playerInputField.text.Trim();
        if (string.IsNullOrEmpty(rawText)) return;

        playerInputField.text = "";
        playerInputField.ActivateInputField();

        string playerName = CharacterCreatorController.CurrentPlayerProfile != null
            ? CharacterCreatorController.CurrentPlayerProfile.characterName
            : "You";

        AppendMessage(playerName, rawText, "#8CC8E8");
        if (playerPortraitSway != null) playerPortraitSway.TriggerReactionHop();

        _history.Add(new ChatMessage { role = "user", content = rawText });
        StartCoroutine(RequestNPCReply());
    }

    private IEnumerator RequestNPCReply()
    {
        _isWaitingForAI = true;
        sendButton.interactable = false;

        // Show subtle typing status at the bottom of the log
        string previousLog = chatLogText.text;
        chatLogText.text = previousLog + $"\n\n<color=#888888><i>{_activeNPC.characterName} is typing...</i></color>";
        ScrollToBottom();

        OllamaRequest payload = new OllamaRequest
        {
            model = modelName,
            messages = _history,
            stream = false
        };

        byte[] bodyRaw = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));

        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            // Restore log before appending the real reply (removes the "is typing..." line)
            chatLogText.text = previousLog;

            if (request.result == UnityWebRequest.Result.Success)
            {
                OllamaResponse response = JsonUtility.FromJson<OllamaResponse>(request.downloadHandler.text);
                string reply = response.message.content.Trim();

                _history.Add(new ChatMessage { role = "assistant", content = reply });
                AppendMessage(_activeNPC.characterName, reply, "#D88C8C");

                if (npcPortraitSway != null) npcPortraitSway.TriggerReactionHop();
            }
            else
            {
                AppendMessage("System", $"[Could not reach local LLM: {request.error}]", "#FF6B6B");
            }
        }

        sendButton.interactable = true;
        _isWaitingForAI = false;
        playerInputField.ActivateInputField();
    }

    private void AppendMessage(string speaker, string body, string nameHexColor)
    {
        // Format *emotes* in warm gold italics so actions stand out from "spoken" text
        string formattedBody = Regex.Replace(body, @"\*(.*?)\*", "<color=#E2B96F><i>*$1*</i></color>");

        string block = $"<b><color={nameHexColor}>{speaker}:</color></b> {formattedBody}";
        chatLogText.text = string.IsNullOrEmpty(chatLogText.text)
            ? block
            : chatLogText.text + "\n\n" + block;

        ScrollToBottom();
    }

    private void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        if (chatScrollRect != null)
        {
            chatScrollRect.verticalNormalizedPosition = 0f;
        }
    }
}