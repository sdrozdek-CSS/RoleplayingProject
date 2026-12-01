using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

[Serializable]
public class RPCharacterSO : ScriptableObject
{
    public string characterName;
    public RPCharacterData.CharacterRaces characterRace;
    public bool isVampire;
    public string titleOrVibe; // e.g., "Pale Nobleman"
    [TextArea(2, 4)]
    public string ambientHook; // e.g., "*stares intensely at a braided string of garlic above the hearth*"
    [TextArea(4, 8)]
    public string llmSystemPersona;
    public Sprite bodySprite;
    public Sprite outfitSprite;
}

public class RPCharacterData
{
    private static string[] fantasyAdjectives = new string[]
    {
        "ancient", "arcane", "bewitched", "blazing", "blessed",
        "bloodthirsty", "celestial", "cursed", "dark", "dawnforged",
        "deadly", "demonic", "divine", "dragon-forged", "dwarven",
        "elder", "elven", "enchanted", "ethereal", "fabled",
        "fallen", "fearsome", "fiery", "forgotten", "frostbitten",
        "gilded", "glorious", "gnarled", "hallowed", "haunted",
        "hidden", "immortal", "infernal", "iron", "legendary",
        "lost", "lunar", "magical", "malevolent", "mighty",
        "mystic", "mythic", "nightmarish", "obsidian", "otherworldly",
        "phantom", "radiant", "runed", "sacred", "savage",
        "shadowy", "shimmering", "silvered", "spectral", "spellbound",
        "stormy", "sunken", "thorned", "thunderous", "twilight",
        "unholy", "vanished", "vengeful", "wandering", "warped",
        "whispering", "wild", "winged", "withered", "wrathful"
    };

    private static string[] fantasyNouns = new string[]
    {
        "acolyte", "alchemist", "amulet", "apparition", "archmage",
        "artifact", "assassin", "banshee", "barbarian", "basilisk",
        "beast", "blade", "cauldron", "centaur", "chimera",
        "crystal", "cyclops", "dagger", "demon", "djinn",
        "dragon", "druid", "dwarf", "elemental", "elf",
        "enchantress", "familiar", "familiar spirit", "forest", "fortress",
        "gargoyle", "gauntlet", "ghost", "giant", "gnome",
        "goblin", "golem", "griffin", "grimoire", "guardian",
        "harpy", "helm", "hermit", "hydra", "imp",
        "knight", "kraken", "lich", "manticore", "medusa",
        "minotaur", "monastery", "monolith", "necromancer", "nymph",
        "ogre", "oracle", "orc", "paladin", "phoenix",
        "portal", "prophet", "relic", "rune", "ranger",
        "scepter", "scroll", "serpent", "shaman", "siren",
        "skeleton", "sorcerer", "specter", "sphinx", "spirit",
        "talisman", "temple", "titan", "troll", "tomb",
        "unicorn", "vampire", "valkyrie", "wand", "warlock",
        "werewolf", "wraith", "wyvern", "wizard", "zombie"
    };
    
    private static string[] ambienceHooks = new string[]
{
    "*stares intensely at a braided string of garlic above the hearth*",
    "*traces a finger along a crack in the stone wall, frowning*",
    "*sniffs the air and mutters something about sulfur*",
    "*glances toward the window as a crow lands on the sill*",
    "*runs a thumb over the pommel of a well-worn dagger*",
    "*counts the candles on the altar, then counts them again*",
    "*taps a rhythm on the table that matches the dripping ceiling*",
    "*lifts a lantern to inspect a dark stain on the floorboards*",
    "*quietly turns a silver coin over and over in one hand*",
    "*peers into a dusty mirror and quickly looks away*",
    "*fingers the frayed edge of an old map spread across the bar*",
    "*tilts an ear toward the cellar door, listening*",
    "*wipes frost from the window with the back of a gloved hand*",
    "*sets a small carved figurine on the table and nudges it forward*",
    "*brushes ash from a cloak that smells faintly of smoke*",
    "*stares at the empty chair across the room a moment too long*",
    "*traces a glowing rune in the air, then snuffs it out*",
    "*checks the salt line along the doorway before sitting down*",
    "*unrolls a scroll and squints at a smudged sigil*",
    "*knocks twice on the wooden beam and waits for an answer*",
    "*polishes a tarnished amulet with the corner of a sleeve*",
    "*watches the hearth fire flicker as if reading something in it*",
    "*drops a single black feather onto the table between you*",
    "*gestures vaguely at the mist pressing against the shutters*",
    "*bites into an apple and pauses, examining the seeds*",
    "*rearranges the bones on the table into a different pattern*",
    "*hums a low tune that makes the dogs outside go quiet*",
    "*rubs a thumb across an old scar and looks toward the door*",
    "*plucks a leaf from a dried sprig and crushes it slowly*",
    "*leans back to study the cobwebs hanging from the rafters*",
    "*slides a chipped teacup aside to reveal a scorched mark*",
    "*quietly sharpens a knife while staring at nothing in particular*",
    "*mutters a name under their breath and glances at the ceiling*",
    "*tilts a candle to let wax drip onto a corner of parchment*",
    "*sniffs a small vial, recoils, and stoppers it hastily*",
    "*draws a circle in the dust and erases half of it*",
    "*listens to the wind and mouths the words it seems to carry*",
    "*clutches a rabbit's foot and glances at the shadowed corner*",
    "*sets down a heavy iron key and slides it toward you*",
    "*watches the reflection in a spoon and frowns at it*"
};

    private static string[] orcTitles = new string[] { "Warrior", "Berserker", "Mercenary", "Sellsword" };
    private static string[] humanTitles = new string[] { "Noble", "Warrior", "Sellsword", "Wanderer", "Mercenary" };
    private static string[] elfTitles = new string[] {"Noble", "Poet", "Wanderer", "Mercenary", "Lord"};

    //private static string[] characterRaces = new string[] {"Human", "Orc", "Elf" };

    public enum CharacterRaces
    {
        Human,
        Orc,
        Elf
    };

    public static string GenerateRandomFantasyName()
    {
        string fullName = "";
        string first = fantasyAdjectives[Random.Range(0, fantasyAdjectives.Length)];
        string second = fantasyNouns[Random.Range(0, fantasyNouns.Length)];
        
        bool addHyphen = Random.Range(0, 2) == 1;
        bool capitalize = Random.Range(0, 2) == 1;
        bool addNumbers  = Random.Range(0, 2) == 1;

        if (capitalize)
        {
            first = first.ToUpper();
            second = second.ToUpper();
        }

        if (addHyphen)
        {
            fullName = first + "_" + second;
        }
        else
        {
            fullName = first + second;
        }

        if (addNumbers)
        {
            fullName += Random.Range(0, 999);
        }

        return fullName;
    }

    public static CharacterRaces GenerateRandomRace()
    {
        int randomRace = Random.Range(0, 4);
        if (randomRace == 0) return CharacterRaces.Human;
        if (randomRace == 1) return CharacterRaces.Orc;
        return CharacterRaces.Elf;
    }

    public static bool DetermineVampirism()
    {
        return Random.Range(0, 11) == 1;
    }

    public static string GenerateTitle(CharacterRaces race, bool vampire)
    {
        string name = "";
        if (vampire) name += "Pale ";
        if (CharacterRaces.Human == race) return name +  humanTitles[Random.Range(0, humanTitles.Length)];
        if (CharacterRaces.Orc == race) return name + orcTitles[Random.Range(0, orcTitles.Length)];
        return name + elfTitles[Random.Range(0, elfTitles.Length)];
    }

    public static string GetRandomAmbienceHook()
    {
        return ambienceHooks[Random.Range(0, ambienceHooks.Length)];
    }

    public static RPCharacterSO GenerateRandomCharacter()
    {
        RPCharacterSO character = ScriptableObject.CreateInstance<RPCharacterSO>();
        character.characterName = GenerateRandomFantasyName();
        character.characterRace = GenerateRandomRace();
        character.isVampire = DetermineVampirism();
        character.titleOrVibe = GenerateTitle(character.characterRace, character.isVampire);
        character.ambientHook = GetRandomAmbienceHook();
        return character;
    }
    
}
