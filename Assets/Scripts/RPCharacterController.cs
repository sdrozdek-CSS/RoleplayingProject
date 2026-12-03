using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class RPCharacterController : MonoBehaviour
{
    [Header("NPC Data")]
    [SerializeField] public WardrobeDatabaseSO wardrobeDatabaseSo;
    [SerializeField] public NonPlayerPaperDollLayerGroup nonPlayerPaperDollLayerGroup;

    private RPCharacterSO nonPlayer1;
    private RPCharacterSO nonPlayer2;
    private RPCharacterSO nonPlayer3;

    private void Start()
    {
        HideAllNonPlayers();
    }

    public void GenerateNonPlayerSprites(RPCharacterSO npc)
    {
        if (npc.characterRace == RPCharacterData.CharacterRaces.TallHuman)
        {
            if (npc.isVampire)
            {
                npc.bodySprite = wardrobeDatabaseSo.tallHumanVampireBodyVariants[0];
            }
            else
            {
                npc.bodySprite = wardrobeDatabaseSo.tallHumanBodyVariants[0];
            }
            npc.hairSprite = wardrobeDatabaseSo.tallHumanHairVariants[Random.Range(0, wardrobeDatabaseSo.tallHumanHairVariants.Count)];
            npc.outfitSprite = wardrobeDatabaseSo.humanOuterwearVariants[Random.Range(0, wardrobeDatabaseSo.humanOuterwearVariants.Count)];
        }
        
        if (npc.characterRace == RPCharacterData.CharacterRaces.ShortHuman)
        {
            if (npc.isVampire)
            {
                npc.bodySprite = wardrobeDatabaseSo.shortHumanVampireBodyVariants[0];
            }
            else
            {
                npc.bodySprite = wardrobeDatabaseSo.shortHumanBodyVariants[0];
            }
            npc.hairSprite = wardrobeDatabaseSo.shortHumanAndElfHairVariants[Random.Range(0, wardrobeDatabaseSo.shortHumanAndElfHairVariants.Count)];
            npc.outfitSprite = wardrobeDatabaseSo.shortHumanAndElfOuterwearVariants[Random.Range(0, wardrobeDatabaseSo.shortHumanAndElfOuterwearVariants.Count)];
        }

        if (npc.characterRace == RPCharacterData.CharacterRaces.Orc)
        {
            npc.bodySprite = wardrobeDatabaseSo.orcBodyVariants[0];
            npc.hairSprite = wardrobeDatabaseSo.tallHumanHairVariants[Random.Range(0, wardrobeDatabaseSo.tallHumanHairVariants.Count)];
            npc.outfitSprite = wardrobeDatabaseSo.humanOuterwearVariants[0];
        }

        if (npc.characterRace == RPCharacterData.CharacterRaces.Elf)
        {
            npc.bodySprite = wardrobeDatabaseSo.elfBodyVariants[0];
            npc.hairSprite = wardrobeDatabaseSo.shortHumanAndElfHairVariants[Random.Range(0, wardrobeDatabaseSo.shortHumanAndElfHairVariants.Count)];
            npc.outfitSprite = wardrobeDatabaseSo.shortHumanAndElfOuterwearVariants[Random.Range(0, wardrobeDatabaseSo.shortHumanAndElfOuterwearVariants.Count)];
        }
    }
    
    public void GenerateNonPlayersForApproach()
    {  
        nonPlayer1 = RPCharacterData.GenerateRandomCharacter();
        nonPlayer2 = RPCharacterData.GenerateRandomCharacter();
        nonPlayer3 = RPCharacterData.GenerateRandomCharacter();
        
        GenerateNonPlayerSprites(nonPlayer1);
        GenerateNonPlayerSprites(nonPlayer2);
        GenerateNonPlayerSprites(nonPlayer3);
    }

    public RPCharacterSO GetFirstCharacter()
    {
        return nonPlayer1;
    }
    
    public RPCharacterSO GetSecondCharacter()
    {
        return nonPlayer2;
    }
    
    public RPCharacterSO GetThirdCharacter()
    {
        return nonPlayer3;
    }

    public void HideAllNonPlayers()
    {
        nonPlayerPaperDollLayerGroup.HideAllLayers();
    }

    public void ShowAllNonPlayers()
    {
        nonPlayerPaperDollLayerGroup.ShowAllLayers();
    }
}
