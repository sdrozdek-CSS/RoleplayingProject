using System.Collections.Generic;
using UnityEngine;

using System;
using System.Collections.Generic;
using UnityEngine;

public enum ExpressionType { Neutral, Happy, Sad, Angry, Surprised, Embarrassed, Smug }

[Serializable]
public struct CharacterExpression
{
    public ExpressionType type;
    public Sprite expressionSprite;
}

[CreateAssetMenu(fileName = "NewCharacter", menuName = "DormVN/Character")]
public class CharacterDataSO : ScriptableObject
{
    public string characterID;
    public string displayName;
    public Sprite baseBodySprite;

    [Header("Style Preferences")] public List<StyleTag> lovedStyles;
    public List<StyleTag> dislikedStyles;

    [Header("Starting Idle Wardrobe")] public List<ClothingItemSO> startingCloset;
    
    [Header("Facial Expressions")]
    public List<CharacterExpression> expressions;

    public Sprite GetExpressionSprite(ExpressionType type)
    {
        foreach (var exp in expressions)
        {
            if (exp.type == type) return exp.expressionSprite;
        }
        return null;
    }

}