using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityPipeline.System.Collections.Immutable;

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
    public static  string[] BodyTypes = new string[] {"Female", "Male"};
    
    [Header("RP Identity (Sent to LLM)")]
    public string characterName = "";
    public string titleOrClass = "";
    [TextArea(3, 6)]
    public string appearanceAndVibe = "";
    public string npcPreference = "";
    public string bodyType = "";

    [Header("12-Layer Paper-Doll Indices")]
    public int bodyVariantIndex;
    public int eyesIndex;
    public int pupilIndex;
    public int eyebrowsIndex;
    public int mouthIndex;
    public int underwearIndex;
    public int outerwearIndex;
    public int hairStyleIndex;
    public int handAccessoryIndex; // Staff, orb, jewelry
    public int tattooIndex;

    [Header("Color Tints")]
    public Color skinTint = Color.white;
    public Color eyeTint = Color.white;
    public Color pupilTint = Color.white;
    public Color hairTint = new Color(0.95f, 0.92f, 0.85f); // Platinum blonde default
    public Color outfitTint = Color.white;

    public void PrintCharacterProfile()
    {
        Debug.Log(bodyVariantIndex);
        Debug.Log(eyesIndex);
        Debug.Log(pupilIndex);
        Debug.Log(eyebrowsIndex);
        Debug.Log(mouthIndex);
        Debug.Log(underwearIndex);
        Debug.Log(outerwearIndex);
        Debug.Log(hairStyleIndex);
        Debug.Log(handAccessoryIndex);
        Debug.Log(tattooIndex);
    }
}