using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class HairstylePair
{
    public string styleName;
    public Sprite hairSprite;
    //public Sprite backHairSprite; // Leave null for short hair
}

[Serializable]
public class PlayerCharacterProfile
{
    [Header("RP Identity (Sent to LLM)")]
    public string characterName = "Morgan";
    public string titleOrClass = "Virgin Princess";
    [TextArea(3, 6)]
    public string appearanceAndVibe =
        "A strikingly curvaceous, regal young woman wearing a skimpy black dress and holding a spell book, " +
        "carrying herself with sheltered royal poise despite being stranded in the brutal Exiled Lands.";

    [Header("12-Layer Paper-Doll Indices")]
    public int bodyVariantIndex;
    public int eyesIndex;
    public int pupilIndex;
    public int eyebrowsIndex;
    public int mouthIndex;
    public int underwearIndex;
    public int bottomOutfitIndex;
    public int topOutfitIndex;
    public int outerwearIndex;
    public int footwearIndex;
    public int hairStyleIndex;
    public int headAccessoryIndex; // Tiara, circlet, horns
    public int handAccessoryIndex; // Staff, orb, jewelry
    public int tattooIndex;

    [Header("Color Tints")]
    public Color skinTint = Color.white;
    public Color eyeTint = Color.white;
    public Color pupilTint = Color.white;
    public Color hairTint = new Color(0.95f, 0.92f, 0.85f); // Platinum blonde default
    public Color outfitTint = Color.white;
}