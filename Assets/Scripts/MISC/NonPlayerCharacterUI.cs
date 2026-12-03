using UnityEngine;
using UnityEngine.UI;

public class NonPlayerCharacterPortraitUI : MonoBehaviour
{
    [Header("Sprite Layers")]
    [SerializeField] private Image baseLayer;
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
        baseLayer.sprite = state.data.baseBodySprite;
        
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