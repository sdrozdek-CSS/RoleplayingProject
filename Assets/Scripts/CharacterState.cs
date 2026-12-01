using System.Collections.Generic;
using UnityEngine;

public class CharacterState
{
    public CharacterDataSO data;
    public int affectionLevel;
    public List<ClothingItemSO> ownedClothes;
    public Dictionary<ClothingSlot, ClothingItemSO> currentlyEquipped;
    public ExpressionType currentExpression = ExpressionType.Neutral;

    public CharacterState(CharacterDataSO data)
    {
        this.data = data;
        this.ownedClothes = new List<ClothingItemSO>(data.startingCloset);
        this.currentlyEquipped = new Dictionary<ClothingSlot, ClothingItemSO>();
    }
}