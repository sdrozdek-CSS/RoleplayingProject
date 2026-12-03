using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "WardrobeDatabase", menuName = "RP Game/Wardrobe Database")]
public class WardrobeDatabaseSO : ScriptableObject
{
    [Header("Player Body Types")]
    public List<Sprite> bodyVariants;
    
    [Header("Female Player Wardrobe Database")]
    public List<Sprite> eyeVariants;
    public List<Sprite> eyebrowVariants;
    public List<Sprite> pupilVariants;
    public List<Sprite> mouthVariants;
    public List<Sprite> underwearVariants;
    public List<Sprite> outerwearVariants;
    public List<HairstylePair> hairStyles;
    public List<Sprite> handAccessories;
    public List<Sprite> tattooVariants;
    
    [Header("Male Player Wardrobe Database")]
    public List<Sprite> maleEyeVariants;
    public List<Sprite> maleEyebrowVariants;
    public List<Sprite> malePupilVariants;
    public List<Sprite> maleMouthVariants;
    public List<Sprite> maleUnderwearVariants;
    public List<Sprite> maleOuterwearVariants;
    public List<HairstylePair> maleHairStyles;
    public List<Sprite> maleHandAccessories;
    public List<Sprite> maleTattooVariants;
    
    [Header("NPC Wardrobe Database")]
    public List<Sprite> orcBodyVariants;
    public List<Sprite> humanBodyVariants;
    public List<Sprite> elfBodyVariants;
    public List<Sprite> humanOuterwearVariants;
    public List<Sprite> shortHumanAndElfOuterwearVariants;
    public List<Sprite> shortHumanBodyVariants;
    public List<Sprite> tallHumanBodyVariants;
    public List<Sprite> tallHumanVampireBodyVariants;
    public List<Sprite> shortHumanVampireBodyVariants;
    public List<Sprite> tallHumanHairVariants;
    public List<Sprite> shortHumanAndElfHairVariants;

    public void ApplyProfileToDoll(PlayerCharacterProfile profile, PaperDollLayerGroup doll)
    {
        if (doll == null || profile == null) return;

        if (profile.bodyVariantIndex == 0)
        {
            ApplySprite(doll.baseBodyLayer, bodyVariants, profile.bodyVariantIndex, profile.skinTint);
            ApplySprite(doll.eyesLayer, eyeVariants, profile.eyesIndex, profile.eyeTint);
            ApplySprite(doll.pupilLayer, pupilVariants, profile.pupilIndex, Color.white);
            ApplySprite(doll.eyebrowsLayer, eyebrowVariants, profile.eyebrowsIndex, profile.hairTint);
            ApplySprite(doll.mouthLayer, mouthVariants, profile.mouthIndex, Color.white);
            ApplySprite(doll.underwearLayer, underwearVariants, profile.underwearIndex, Color.white);
            ApplySprite(doll.outerwearLayer, outerwearVariants, profile.outerwearIndex, profile.outfitTint);
            ApplySprite(doll.handAccessoryLayer, handAccessories, profile.handAccessoryIndex, Color.white);
            ApplySprite(doll.tattooLayer, tattooVariants, profile.tattooIndex, Color.black);

            if (hairStyles != null && hairStyles.Count > 0)
            {
                int safeHairIdx = Mathf.Clamp(profile.hairStyleIndex, 0, hairStyles.Count - 1);
                HairstylePair chosenHair = hairStyles[safeHairIdx];
                SetSingleImage(doll.hairLayer, chosenHair.hairSprite, profile.hairTint);
            }
            else
            {
                SetSingleImage(doll.hairLayer, null, Color.white);
            }
        }
        else
        {
            ApplySprite(doll.baseBodyLayer, bodyVariants, profile.bodyVariantIndex, profile.skinTint);
            ApplySprite(doll.eyesLayer, maleEyeVariants, profile.eyesIndex, profile.eyeTint);
            ApplySprite(doll.pupilLayer, malePupilVariants, profile.pupilIndex, Color.white);
            ApplySprite(doll.eyebrowsLayer, maleEyebrowVariants, profile.eyebrowsIndex, profile.hairTint);
            ApplySprite(doll.mouthLayer, maleMouthVariants, profile.mouthIndex, Color.white);
            ApplySprite(doll.underwearLayer, maleUnderwearVariants, profile.underwearIndex, Color.white);
            ApplySprite(doll.outerwearLayer, maleOuterwearVariants, profile.outerwearIndex, profile.outfitTint);
            ApplySprite(doll.handAccessoryLayer, maleHandAccessories, profile.handAccessoryIndex, Color.white);
            ApplySprite(doll.tattooLayer, maleTattooVariants, profile.tattooIndex, Color.black);

            if (maleHairStyles != null && maleHairStyles.Count > 0)
            {
                int safeHairIdx = Mathf.Clamp(profile.hairStyleIndex, 0, maleHairStyles.Count - 1);
                HairstylePair chosenHair = maleHairStyles[safeHairIdx];
                SetSingleImage(doll.hairLayer, chosenHair.hairSprite, profile.hairTint);
            }
            else
            {
                SetSingleImage(doll.hairLayer, null, Color.white);
            }
        }

        
    }
    
    public void ApplyProfileToNPC(RPCharacterSO character, NonPlayerPaperDollLayerGroup doll)
    {
        if (doll == null) return;

        ApplySprite(doll.baseBodyLayer, character.bodySprite);
        ApplySprite(doll.outerwearLayer, character.outfitSprite);
        ApplySprite(doll.hairLayer, character.hairSprite);
        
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
    
    private void ApplySprite(Image target, Sprite pool)
    {
        if (target == null) return;
        SetSingleImage(target, pool);
    }

    private void SetSingleImage(Image target, Sprite sprite)
    {
        if (target == null) return;
        if (sprite == null)
        {
            target.enabled = false;
            return;
        }
        target.enabled = true;
        target.sprite = sprite;
    }
}