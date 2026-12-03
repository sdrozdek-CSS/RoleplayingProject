using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;

public class RPTestRunner : MonoBehaviour
{
    [Header("Test Assets")]
    [SerializeField] private CharacterDataSO testCharacterData;
    [SerializeField] private CharacterDataSO testNonCharacterData;
    [SerializeField] private ClothingItemSO testSwapItem;

    [Header("UI References")]
    [SerializeField] private PlayerCharacterPortraitUI activeCharacterUI;
    [SerializeField] private NonPlayerCharacterPortraitUI otherCharacterUI;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueBodyText;
    
    [Header("Background Images")]
    [SerializeField] private List<Sprite> backgroundImages;
    [SerializeField] private Image backgroundImage;

    private CharacterState _currentCharacterState;
    private CharacterState _otherCharacterState;
    private Sprite _backgroundImage;

    private void Start()
    {
        backgroundImage.sprite = backgroundImages[0];
        InitializeCharacterUI(testCharacterData, _currentCharacterState, true);
        InitializeCharacterUI(testNonCharacterData, _otherCharacterState, false);
    }

    private void InitializeCharacterUI(CharacterDataSO characterData, CharacterState state, bool playerCharacter)
    {
        if (testCharacterData == null || activeCharacterUI == null)
        {
            Debug.LogError("VNTestRunner is missing TestCharacterData or ActiveCharacterUI in the Inspector!");
            return;
        }

        // 1. Initialize runtime state from the ScriptableObject template
        state = new CharacterState(characterData);

        // 2. Equip whatever is in their startingCloset
        foreach (var item in characterData.startingCloset)
        {
            if (item != null)
            {
                state.currentlyEquipped[item.slot] = item;
            }
        }

        // 3. Push the state to the UI
        if (playerCharacter)
        {
            activeCharacterUI.RenderCharacter(state);
        }
        else
        {
            otherCharacterUI.RenderCharacter(state);
        }
        
        // 4. Populate placeholder dialogue safely
        if (speakerNameText != null) speakerNameText.text = characterData.displayName;
        if (dialogueBodyText != null) dialogueBodyText.text = "Testing portrait alignment! Press SPACE to swap an item.";
    }

    private void Update()
    {
         
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && testSwapItem != null)
        {
            _currentCharacterState.currentlyEquipped[testSwapItem.slot] = testSwapItem;
            activeCharacterUI.RenderCharacter(_currentCharacterState);
            if (dialogueBodyText != null) dialogueBodyText.text = $"Equipped {testSwapItem.itemName}!";
        } 
        
    }
}