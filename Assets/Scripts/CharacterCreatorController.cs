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

    [Header("Scene Transition")]
    [SerializeField] private string rpHubSceneName = "rpHubScene";
    
    private PlayerCharacterProfile _draft = new PlayerCharacterProfile();

    private void Start()
    {
        if (nameInput != null) nameInput.text = _draft.characterName;
        if (titleInput != null) titleInput.text = _draft.titleOrClass;
        if (appearanceBioInput != null) appearanceBioInput.text = _draft.appearanceAndVibe;

        RefreshPreview();
    }

    // --- UI Button Cycler Methods (Pass +1 for Next, -1 for Previous) ---
    public void CycleBody(int delta) => CycleIndex(ref _draft.bodyVariantIndex, wardrobeDatabase.bodyVariants.Count, delta);
    public void CycleEyes(int delta) => CycleIndex(ref _draft.eyesIndex, wardrobeDatabase.eyeVariants.Count, delta);
    public void CyclePupils(int delta) => CycleIndex(ref _draft.pupilIndex, wardrobeDatabase.pupilVariants.Count, delta);
    public void CycleEyebrows(int delta) => CycleIndex(ref _draft.eyebrowsIndex, wardrobeDatabase.eyebrowVariants.Count, delta);
    public void CycleMouth(int delta) => CycleIndex(ref _draft.mouthIndex, wardrobeDatabase.mouthVariants.Count, delta);
    public void CycleUnderwear(int delta) => CycleIndex(ref _draft.underwearIndex, wardrobeDatabase.underwearVariants.Count, delta);
    public void CycleOuterwear(int delta) => CycleIndex(ref _draft.outerwearIndex, wardrobeDatabase.outerwearVariants.Count, delta);
    public void CycleHair(int delta) => CycleIndex(ref _draft.hairStyleIndex, wardrobeDatabase.hairStyles.Count, delta);
    public void CycleHandAccessory(int delta) => CycleIndex(ref _draft.handAccessoryIndex, wardrobeDatabase.handAccessories.Count, delta);
    public void CycleTattoo(int delta) => CycleIndex(ref _draft.tattooIndex, wardrobeDatabase.tattooVariants.Count, delta);

    // --- Color Swatch Handlers (Hook up to colored UI Buttons) ---
    public void SetSkinColor(Image swatch) { _draft.skinTint = swatch.color; RefreshPreview(); }
    public void SetEyeColor(Image swatch) { _draft.eyeTint = swatch.color; RefreshPreview(); }
    public void SetHairColor(Image swatch) { _draft.hairTint = swatch.color; RefreshPreview(); }
    public void SetOutfitColor(Image swatch) { _draft.outfitTint = swatch.color; RefreshPreview(); }

    private void CycleIndex(ref int index, int count, int delta)
    {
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
        if (nameInput != null && !string.IsNullOrWhiteSpace(nameInput.text))
            _draft.characterName = nameInput.text.Trim();

        if (titleInput != null && !string.IsNullOrWhiteSpace(titleInput.text))
            _draft.titleOrClass = titleInput.text.Trim();

        if (appearanceBioInput != null && !string.IsNullOrWhiteSpace(appearanceBioInput.text))
            _draft.appearanceAndVibe = appearanceBioInput.text.Trim();

        CurrentPlayerProfile = _draft;
        SceneManager.LoadScene(rpHubSceneName);
    }
}