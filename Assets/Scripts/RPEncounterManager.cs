using System;
using System.Collections.Generic;
using Ink.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[Serializable]
public class DormRoomEntry
{
    public string roomName;
    public Sprite backgroundSprite;
}

[Serializable]
public class CharacterEncounterEntry
{
    public CharacterDataSO characterData;
    public string inkKnotName;
}

public class DormEncounterManager : MonoBehaviour
{
    [Header("Ink Story")]
    [SerializeField] private TextAsset inkJSONAsset;
    private Story _inkStory;

    [Header("Locations & Characters")]
    [SerializeField] private List<DormRoomEntry> rooms;
    [SerializeField] private CharacterState playerCharacter;

    [Header("UI References")]
    [SerializeField] private Image roomBackgroundImage;
    [SerializeField] private Sprite playerMenuBackgroundImage;
    [SerializeField] private PlayerCharacterPortraitUI activeCharacterUI;
    [SerializeField] private GameObject dialogueBoxPanel;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueBodyText;

    [Header("Choice Buttons")]
    [SerializeField] private Transform choiceButtonContainer;
    [SerializeField] private Button choiceButtonPrefab;
    
    [Header("Navigation Buttons")]
    [SerializeField] private Transform navigationButtonContainer;
    [SerializeField] private Button navigationButtonPrefab;
    
    [Header("Opening Tour Sequence")]
    [SerializeField] private bool playIntroOnStart = true;
    [SerializeField] private CharacterDataSO introGuideData;
    [SerializeField] private string introKnotName = "introduction";

    private Dictionary<string, CharacterState> _characterState = new Dictionary<string, CharacterState>();
    private CharacterState _activeState;
    private bool _inDialogue;
    private int _lastChoiceFrame = -1;
    private int _lastRandomRoomIndex;
    private int _lastRandomCharacterIndex;
    private bool _menuOpen;

    private void Awake()
    {
        _inkStory = new Story(inkJSONAsset.text);
        _activeState = CreateCharacterState(playerCharacter.data);
    }

    private CharacterState CreateCharacterState(CharacterDataSO data)
    {
        var state = new CharacterState(data);
        foreach (var item in data.startingCloset)
        {
            if (item != null) state.currentlyEquipped[item.slot] = item;
        }
        return state;
    }

    private void Start()
    {
        StartCharacterEncounter(_activeState);
    }

    private void Update()
    {
        // Prevent the same click that selected a UI button from also advancing dialogue
        if (Time.frameCount == _lastChoiceFrame) return;

        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool clickPressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool mPressed = Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;

        // Ignore mouse clicks that hit a UI Button (like Choice buttons or Explore button)
        if (clickPressed && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            clickPressed = false;
        }

        if (!spacePressed && !clickPressed && !mPressed) return;

        if (_inDialogue)
        {
            // Only advance via Space/Click when waiting for player to read a line (not during choices)
            if (_inkStory.currentChoices.Count == 0)
            {
                AdvanceDialogue();
            }
        }
        else if (mPressed && !_menuOpen)
        {
            _menuOpen = true;
            OpenPlayerMenu();
                
        }
        else if (mPressed && _menuOpen)
        {
            ClosePlayerMenu();
        }
        else
        {
            // Conversation ended or room was empty -> move to next random room
            
        }
    }

    public void OpenPlayerMenu()
    {
        roomBackgroundImage.sprite = playerMenuBackgroundImage;
        dialogueBoxPanel.SetActive(false);
        //activeCharacterUI.RenderCharacter(_characterStates["player"]);
    }

    public void ClosePlayerMenu()
    {
        _menuOpen = false;
        activeCharacterUI.gameObject.SetActive(false);
        dialogueBoxPanel.SetActive(true);
        roomBackgroundImage.sprite = rooms[_lastRandomRoomIndex].backgroundSprite;
    }
    

    private void StartCharacterEncounter(CharacterState entry)
    {
        _activeState.currentExpression = ExpressionType.Neutral;

        activeCharacterUI.gameObject.SetActive(true);
        activeCharacterUI.RenderCharacter(_activeState);

        dialogueBoxPanel.SetActive(true);
        _inDialogue = true;
        
        //AdvanceDialogue();
    }

    public void AdvanceDialogue()
    {
        ClearChoices();

        if (_inkStory.canContinue)
        {
            string line = _inkStory.Continue().Trim();
            ParseInkTags(_inkStory.currentTags);
            dialogueBodyText.text = line;

            if (_inkStory.currentChoices.Count > 0)
            {
                DisplayChoices();
            }
        }
        else if (_inkStory.currentChoices.Count == 0)
        {
            _inDialogue = false;
            OpenNavigationMenu();
            dialogueBodyText.text = "(Conversation ended. Press SPACE or click to move to another room.)";
            
        }
    }

    public void OpenNavigationMenu()
    {
        if (navigationButtonContainer == null && navigationButtonPrefab == null) return;
        
        Button btn = Instantiate(navigationButtonPrefab, navigationButtonContainer );
        btn.GetComponentInChildren<TextMeshProUGUI>().text = "Roam Around";
        
        btn.onClick.AddListener(() =>
        {
            
        });
        
    }

    private void ParseInkTags(List<string> tags)
    {
        foreach (string tag in tags)
        {
            string[] parts = tag.Split(':');
            if (parts.Length != 2) continue;

            string key = parts[0].Trim().ToLower();
            string val = parts[1].Trim();

            if (key == "speaker" && speakerNameText != null)
            {
                speakerNameText.text = val;
            }
            else if (key == "expression" && _activeState != null)
            {
                if (Enum.TryParse(val, true, out ExpressionType parsedExp))
                {
                    _activeState.currentExpression = parsedExp;
                    activeCharacterUI.RenderCharacter(_activeState);
                }
            } else if (key == "room" && roomBackgroundImage != null)
            {
                DormRoomEntry matchedRoom = rooms.Find(r =>
                    r.roomName.Equals(val, StringComparison.OrdinalIgnoreCase));

                if (matchedRoom != null)
                {
                    roomBackgroundImage.sprite = matchedRoom.backgroundSprite;
                }
                else
                {
                    Debug.LogWarning($"Ink requested room '{val}', but no matching Room Name exists in DormEncounterManager!");
                }
            }
        }
    }

    private void DisplayChoices()
    {
        if (choiceButtonContainer == null || choiceButtonPrefab == null) return;

        for (int i = 0; i < _inkStory.currentChoices.Count; i++)
        {
            Choice choice = _inkStory.currentChoices[i];
            Button btn = Instantiate(choiceButtonPrefab, choiceButtonContainer);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = choice.text;

            int choiceIndex = i;
            btn.onClick.AddListener(() =>
            {
                _lastChoiceFrame = Time.frameCount;
                _inkStory.ChooseChoiceIndex(choiceIndex);
                AdvanceDialogue();
            });
        }
    }

    private void ClearChoices()
    {
        if (choiceButtonContainer == null) return;
        foreach (Transform child in choiceButtonContainer)
        {
            Destroy(child.gameObject);
        }
    }
    
    private void ClearNavigationChoices()
    {
        if (navigationButtonContainer == null) return;
        foreach (Transform child in navigationButtonContainer)
        {
            Destroy(child.gameObject);
        }
    }
}