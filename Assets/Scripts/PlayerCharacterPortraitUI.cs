using UnityEngine;
using UnityEngine.UI;

public class PlayerCharacterPortraitUI : MonoBehaviour
{
    [Header("Sprite Layers")]
    [SerializeField] private Image hairLayer;
    [SerializeField] private Image baseBodyImage;
    [SerializeField] private Image bookLayer;
    [SerializeField] private Image tattooLayer;
    [SerializeField] private Image eyebrowLayer;
    [SerializeField] private Image pupilLayer;
    [SerializeField] private Image eyeLayer;
    [SerializeField] private Image mouthLayer;
    [SerializeField] private Image underwearLayer;
    [SerializeField] private Image outfitLayer;
    [SerializeField] private Image expressionImage;

    public void RenderCharacter(CharacterState state)
    {
        if (state == null || state.data == null)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        baseBodyImage.sprite = state.data.baseBodySprite;
        
        if (state.data.baseBodySprite != null)
        {
            RectTransform rt = GetComponent<RectTransform>();
            float spriteAspect = state.data.baseBodySprite.rect.width / state.data.baseBodySprite.rect.height;
            rt.sizeDelta = new Vector2(rt.sizeDelta.y * spriteAspect, rt.sizeDelta.y);
        }
        
        Sprite expSprite = state.data.GetExpressionSprite(state.currentExpression);
        
        if (expSprite != null)
        {
            expressionImage.sprite = expSprite;
            expressionImage.enabled = true;
        }
        else
        {
            expressionImage.enabled = false;
        }
        
        ApplySlotSprite(state, ClothingSlot.Hair, hairLayer);
        ApplySlotSprite(state, ClothingSlot.Book, bookLayer);
        ApplySlotSprite(state, ClothingSlot.Tattoo, tattooLayer);
        ApplySlotSprite(state, ClothingSlot.Eyebrow, eyebrowLayer);
        ApplySlotSprite(state, ClothingSlot.Pupil, pupilLayer);
        ApplySlotSprite(state, ClothingSlot.Eye, eyeLayer);
        //ApplySlotSprite(state, ClothingSlot.SecondHair, secondHairLayer);
        ApplySlotSprite(state, ClothingSlot.Mouth, mouthLayer);
        //ApplySlotSprite(state, ClothingSlot.Bangs, bangsLayer);
        ApplySlotSprite(state, ClothingSlot.Underwear, underwearLayer);
        ApplySlotSprite(state, ClothingSlot.Outfit, outfitLayer);
    }

    private void ApplySlotSprite(CharacterState state, ClothingSlot slot, Image targetLayer)
    {
        if (state.currentlyEquipped.TryGetValue(slot, out ClothingItemSO item) && item != null && item.characterOverlay != null)
        {
            targetLayer.sprite = item.characterOverlay;
            targetLayer.enabled = true;
        }
        else
        {
            targetLayer.sprite = null;
            targetLayer.enabled = false;
        }
    }
    
    public void ApplyExpressionSprite(CharacterState state)
    {
        Sprite expSprite = state.data.GetExpressionSprite(state.currentExpression);
        if (expSprite != null)
        {
            expressionImage.sprite = expSprite;
            expressionImage.enabled = true;
        }
    }
}