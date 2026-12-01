using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "WardrobeDatabase", menuName = "RP Game/Wardrobe Database")]
public class WardrobeDatabaseSO : ScriptableObject
{
    public List<Sprite> bodyVariants;
    public List<Sprite> eyeVariants;
    public List<Sprite> eyebrowVariants;
    public List<Sprite> pupilVariants;
    public List<Sprite> mouthVariants;
    public List<Sprite> underwearVariants;
    public List<Sprite> outerwearVariants;
    public List<HairstylePair> hairStyles;
    public List<Sprite> handAccessories;
    public List<Sprite> tattooVariants;

    public void ApplyProfileToDoll(PlayerCharacterProfile profile, PaperDollLayerGroup doll)
    {
        if (doll == null || profile == null) return;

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
}