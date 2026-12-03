using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "OtherWardrobeDatabase", menuName = "RP Game/Other Wardrobe Database")]
public class OtherWardrobeDatabaseSO : ScriptableObject
{
    public List<Sprite> orcBodyVariants;
    public List<Sprite> humanBodyVariants;
    public List<Sprite> elfBodyVariants;
    public List<Sprite> humanOuterwearVariants;
    public List<Sprite> elfOuterwearVariants;

    public void ApplyProfileToNPC(RPCharacterSO character, NonPlayerPaperDollLayerGroup doll)
    {
        if (doll == null) return;

        ApplySprite(doll.baseBodyLayer, character.bodySprite);
        ApplySprite(doll.outerwearLayer, character.outfitSprite);
        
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