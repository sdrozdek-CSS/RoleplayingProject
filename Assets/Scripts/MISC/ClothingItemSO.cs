using UnityEngine;

public enum ClothingSlot { Hair, Book, Tattoo, Eyebrow, Pupil, Eye, Mouth, Underwear, Outfit }
public enum StyleTag { Grunge, Preppy, Cozy, Streetwear, Vintage, Sporty }

[CreateAssetMenu(fileName = "NewClothingItem", menuName = "DormVN/Clothing Item")]
public class ClothingItemSO : ScriptableObject
{
    public string itemID;
    public string itemName;
    public ClothingSlot slot;
    public StyleTag[] styleTags;
    
    [Header("Visuals")]
    public Sprite icon;             // For the closet/trading UI
    public Sprite characterOverlay; // Transparent PNG aligned to character base
}