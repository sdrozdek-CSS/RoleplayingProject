using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterCreatorController : MonoBehaviour
{
    // Persists in memory across scene loads so ConanRPHub can read it immediately
    public static PlayerCharacterProfile CurrentPlayerProfile = new PlayerCharacterProfile();

    [Header("Wardrobe")] 
    [SerializeField] private WardrobeDatabaseSO wardrobeDatabase;
    
    [Header("Target Preview Prefab")]
    [SerializeField] private PaperDollLayerGroup previewDoll;

    [Header("RP Bio Input Fields")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField titleInput;
    [SerializeField] private TMP_InputField appearanceBioInput;
    [SerializeField] private Button createButton;
    [SerializeField] private TMP_Dropdown preferenceDropdown;

    [Header("Scene Transition")]
    [SerializeField] private string rpHubSceneName = "rpHubScene";
    
    private PlayerCharacterProfile _draft = new PlayerCharacterProfile();

    private void Start()
    {
        if (nameInput != null) nameInput.text = _draft.characterName;
        if (titleInput != null) titleInput.text = _draft.titleOrClass;
        if (appearanceBioInput != null) appearanceBioInput.text = _draft.appearanceAndVibe;
        
        RefreshPreview();
        
        createButton.onClick.AddListener(() => 
        {
            ConfirmAndEnterWorld();
        });
    }

    // --- UI Button Cycler Methods (Pass +1 for Next, -1 for Previous) ---
    public void CycleBody(int delta) => CycleBodyIndex(ref _draft.bodyVariantIndex, wardrobeDatabase.bodyVariants.Count, delta);
    public void CycleEyes(int delta) => CycleIndex(ref _draft.eyesIndex,
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.eyeVariants.Count : wardrobeDatabase.maleEyeVariants.Count, delta);
    public void CyclePupils(int delta) => CycleIndex(ref _draft.pupilIndex, 
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.pupilVariants.Count : wardrobeDatabase.malePupilVariants.Count, delta);
    public void CycleEyebrows(int delta) => CycleIndex(ref _draft.eyebrowsIndex, 
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.eyebrowVariants.Count : wardrobeDatabase.maleEyebrowVariants.Count, delta);
    public void CycleMouth(int delta) => CycleIndex(ref _draft.mouthIndex,
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.mouthVariants.Count : wardrobeDatabase.maleMouthVariants.Count, delta);
    public void CycleUnderwear(int delta) => CycleIndex(ref _draft.underwearIndex,
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.underwearVariants.Count : wardrobeDatabase.maleUnderwearVariants.Count, delta);
    public void CycleOuterwear(int delta) => CycleIndex(ref _draft.outerwearIndex,
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.outerwearVariants.Count : wardrobeDatabase.maleOuterwearVariants.Count, delta);
    public void CycleHair(int delta) => CycleIndex(ref _draft.hairStyleIndex, 
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.hairStyles.Count : wardrobeDatabase.maleHairStyles.Count, delta);
    public void CycleHandAccessory(int delta) => CycleIndex(ref _draft.handAccessoryIndex,
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.handAccessories.Count : wardrobeDatabase.maleHandAccessories.Count, delta);
    public void CycleTattoo(int delta) => CycleIndex(ref _draft.tattooIndex, 
        _draft.bodyVariantIndex.Equals(0) ? wardrobeDatabase.tattooVariants.Count : wardrobeDatabase.maleTattooVariants.Count, delta);

    // --- Color Swatch Handlers (Hook up to colored UI Buttons) ---
    public void SetSkinColor(Image swatch) { _draft.skinTint = swatch.color; RefreshPreview(); }
    public void SetEyeColor(Image swatch) { _draft.eyeTint = swatch.color; RefreshPreview(); }
    public void SetHairColor(Image swatch) { _draft.hairTint = swatch.color; RefreshPreview(); }
    public void SetOutfitColor(Image swatch) { _draft.outfitTint = swatch.color; RefreshPreview(); }
    
    private void CycleBodyIndex(ref int index, int count, int delta)
    {
        if (count == 0) return;
        Debug.Log("Bodt index: " + index);
        index = (index + delta + count) % count;
        _draft.bodyVariantIndex = index;
        _draft.eyesIndex = 0;
        _draft.pupilIndex = 0;
        _draft.eyebrowsIndex = 0;
        _draft.mouthIndex = 0;
        _draft.underwearIndex = 0;
        _draft.outerwearIndex = 0;
        _draft.hairStyleIndex = 0;
        _draft.handAccessoryIndex = 0; // Staff, orb, jewelry
        _draft.tattooIndex = 0;
        RefreshPreview();
    }
    
    private void CycleIndex(ref int index, int count, int delta)
    {
        //_draft.PrintCharacterProfile();
        if (count == 0) return;
        index = (index + delta + count) % count;
        RefreshPreview();
    }

    public void RefreshPreview()
    {
        wardrobeDatabase.ApplyProfileToDoll(_draft, previewDoll);
    }

    /// <summary>
    /// Renders any PlayerCharacterProfile onto a PaperDollLayerGroup.
    /// Can also be called in ConanRPHub.Start() to render CurrentPlayerProfile!
    /// </summary>
    public void RenderProfileToDoll(PlayerCharacterProfile profile, PaperDollLayerGroup doll)
    {
        if (doll == null || profile == null) return;

        ApplySprite(doll.baseBodyLayer, wardrobeDatabase.bodyVariants, profile.bodyVariantIndex, profile.skinTint);
        ApplySprite(doll.eyesLayer, wardrobeDatabase.eyeVariants, profile.eyesIndex, profile.eyeTint);
        ApplySprite(doll.pupilLayer, wardrobeDatabase.pupilVariants, profile.pupilIndex, profile.pupilTint);
        ApplySprite(doll.eyebrowsLayer, wardrobeDatabase.eyebrowVariants, profile.eyebrowsIndex, profile.hairTint);
        ApplySprite(doll.mouthLayer, wardrobeDatabase.mouthVariants, profile.mouthIndex, Color.white);
        ApplySprite(doll.underwearLayer, wardrobeDatabase.underwearVariants, profile.underwearIndex, Color.white);
        ApplySprite(doll.outerwearLayer, wardrobeDatabase.outerwearVariants, profile.outerwearIndex, profile.outfitTint);
        ApplySprite(doll.handAccessoryLayer, wardrobeDatabase.handAccessories, profile.handAccessoryIndex, Color.white);
        ApplySprite(doll.tattooLayer, wardrobeDatabase.tattooVariants, profile.tattooIndex, Color.black);

        // Apply split Front + Back hair layers
        if (wardrobeDatabase.hairStyles != null && wardrobeDatabase.hairStyles.Count > 0)
        {
            int safeHairIdx = Mathf.Clamp(profile.hairStyleIndex, 0, wardrobeDatabase.hairStyles.Count - 1);
            HairstylePair chosenHair = wardrobeDatabase.hairStyles[safeHairIdx];

            SetSingleImage(doll.hairLayer, chosenHair.hairSprite, profile.hairTint);
        }
        else
        {
            SetSingleImage(doll.hairLayer, null, Color.white);
        }
    }

    private void ApplySprite(Image target, List<Sprite> pool, int index, Color tint)
    {
        if (target == null) return;
        if (pool == null || pool.Count == 0)
        {
            target.enabled = false;
            return;
        }

        int safeIndex = Mathf.Clamp(index, 0, pool.Count - 1);
        SetSingleImage(target, pool[safeIndex], tint);
    }

    private void SetSingleImage(Image target, Sprite sprite, Color tint)
    {
        if (target == null) return;
        if (sprite == null)
        {
            target.enabled = false;
            return;
        }

        target.enabled = true;
        target.sprite = sprite;
        target.color = tint;
    }

    public void ConfirmAndEnterWorld()
    {
        var creationError = false;
        
        if (nameInput != null && !string.IsNullOrWhiteSpace(nameInput.text) && nameInput.text.Length > 4) 
            _draft.characterName = nameInput.text.Trim();
        else 
            creationError = true;

        if (titleInput != null && !string.IsNullOrWhiteSpace(titleInput.text) && titleInput.text.Length > 4)
            _draft.titleOrClass = titleInput.text.Trim();
        else 
            creationError = true;
        
        if (appearanceBioInput != null && !string.IsNullOrWhiteSpace(appearanceBioInput.text) &&  appearanceBioInput.text.Length > 4)
            _draft.appearanceAndVibe = appearanceBioInput.text.Trim();
        else 
            creationError = true;
        
        if (preferenceDropdown != null)
            _draft.npcPreference = preferenceDropdown.options[preferenceDropdown.value].text;
        else 
            creationError = true;

        _draft.bodyType = PlayerCharacterProfile.BodyTypes[_draft.bodyVariantIndex];
        
        
        if (!creationError)
        {
            CurrentPlayerProfile = _draft;
            SceneManager.LoadScene(rpHubSceneName);
        } else 
            Console.Write("Please fill out every field!");
    }

    public void Update()
    {
        if (nameInput.text.Length <= 4)
            nameInput.textComponent.color = Color.red;
        else
            nameInput.textComponent.color = Color.black;
        
        if (titleInput.text.Length <= 4)
            titleInput.textComponent.color = Color.red;
        else
            titleInput.textComponent.color = Color.black;
        
        if (appearanceBioInput.text.Length <= 4)
            appearanceBioInput.textComponent.color = Color.red;
        else
            appearanceBioInput.textComponent.color = Color.black;
    }   
}