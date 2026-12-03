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
    public Sprite hairSprite;

    public string GetCharacterRaceString()
    {
        if (characterRace == RPCharacterData.CharacterRaces.TallHuman ||
            characterRace == RPCharacterData.CharacterRaces.ShortHuman)
        {
            return "Human";
        }
        
        if (characterRace == RPCharacterData.CharacterRaces.Elf) return "Elf";

        return "Orc";
    }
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
    
    private static string[] humanCharacterDetailsAndQuirks = new string[]
{
    "A weathered human ship captain with salt-crusted braids — cannot swim and has never told a soul aboard.",
    "A human paladin with a spotless silver breastplate — privately terrified of horses and walks everywhere instead.",
    "A human witch-hunter in a weathered grey coat — carries a small pouch of his own mother's ashes for luck.",
    "A human cleric with a warm smile — has been quietly embezzling temple funds to pay off a gambling debt.",
    "A human duelist with a rapier at his hip — practices his insults alone in the mirror every morning.",
    "A human gravedigger with a rusty spade — has memorized the name of every soul he has buried and recites them at night.",
    "A human ranger with a wolf companion — the wolf is borrowed and must be returned to its true owner by winter.",
    "A human necromancer in a scholar's robe — only raises the dead to ask them for cooking recipes.",
    "A human merchant with rings on every finger — keeps a ledger of every customer he has cheated and donates the guilt-money to shrines.",
    "A human guard captain with a dented helm — secretly writes letters to the criminal he let escape years ago.",
    "A human innkeeper with a stained apron — hides a runaway noble's child in the attic and calls her a scullery maid.",
    "A human cartographer with ink-stained fingers — deliberately misdraws one road on every map so he alone can find his way back.",
    "A human bounty hunter with a scar across his jaw — releases every mark who begs, then reports them as fled.",
    "A human court jester with bells on his cap — is the spymaster's most trusted informant and hates the sound of laughter.",
    "A human blacksmith with a burn-scarred forearm — forges counterfeit coins in secret and spends them only in distant towns.",
    "A human priestess with a silver censer — has lost her faith entirely and goes through the motions to comfort her flock.",
    "A human fisherman with a tangled net — saw something in the deep as a boy and has never eaten fish since.",
    "A human general with a chest of medals — privately funds a deserters' sanctuary in the hills.",
    "A human seamstress with a pin cushion on her wrist — stitches hidden messages into the hems of noble gowns for a rebel cell.",
    "A human alchemist with singed gloves — has never once successfully brewed the potion she claims to specialize in.",
    "A human bard with a battered lute — has never written his own songs and steals them from travelers.",
    "A human executioner with a polished axe — visits the families of the condemned in disguise to deliver their last words.",
    "A human nobleman with a jeweled cane — is secretly bankrupt and has been pawning heirlooms one by one.",
    "A human librarian with ink-stained cuffs — has been quietly rewriting history books to protect a disgraced ancestor.",
    "A human stablehand with straw in his hair — whispers to the horses because he trusts them more than people.",
    "A human tax collector with a heavy satchel — skims a coin from every payment and buries the hoard beneath his mother's grave.",
    "A human tavern keeper with flour-dusted sleeves — hides a locked chest of stolen noble signet rings beneath the ale barrels.",
    "A human soldier with a frayed uniform — keeps a tally of every comrade lost and writes their names on his shield.",
    "A human fortune teller with clinking bracelets — genuinely sees glimpses of the future and lies about them to avoid the attention.",
    "A human architect with rolled blueprints — builds secret passages into every manor he designs and keeps the master key."
};

    private static string[] elfCharacterDetailsAndQuirks = new string[]
{
    "An elven ranger who speaks to the trees — actually cannot understand them and has been faking it for three centuries.",
    "An elven court bard in silk and silver — was exiled for a song that accidentally revealed the queen's affair.",
    "An elven archmage in star-embroidered robes — keeps a mundane pet cat he insists is a transformed rival.",
    "An elven herbalist with a satchel of dried blooms — is allergic to every plant she handles and hides the sneezing.",
    "An elven bladesinger with a moonlit sword — is secretly tone-deaf and mouths the words to every spell.",
    "An elven ambassador with a serene smile — secretly funds a rebel faction back home and reads their letters aloud to herself.",
    "An elven gardener with soil under her nails — plants a single black rose at the site of every battle she survives.",
    "An elven smith with silver-ringed fingers — cannot bear the sound of hammering and hires a human to strike the anvil for her.",
    "An elven scout with a feathered cloak — keeps a detailed journal of every human she has ever found charming and hides it from her kin.",
    "An elven healer with a crystal pendant — has secretly euthanized patients who begged and tells no one.",
    "An elven duelist with a rapier of woven silver — sends anonymous apologies to every opponent she wounded.",
    "An elven scholar with a tower full of books — cannot read the oldest script in her collection and pays a dwarf to translate it.",
    "An elven warden with a bow of pale wood — is secretly terrified of the forest at night and keeps fires burning through all seasons.",
    "An elven envoy with embroidered gloves — has fallen in love with a mortal and asks each new human for news of him.",
    "An elven jeweler with a loupe on a cord — marks every piece she sells with a tiny hidden flaw so she can identify it if stolen.",
    "An elven dancer with ribbons in her hair — was once a thief and still picks the occasional pocket out of habit.",
    "An elven falconer with a bird on her wrist — the falcon is a spy for a rival house and she knows it.",
    "An elven alchemist with violet-stained fingertips — brews a poison she has never had the courage to use.",
    "An elven sailor with wind-tangled hair — has not set foot in her homeland for two hundred years and refuses to say why.",
    "An elven priestess with a moonstone circlet — has been secretly meeting a heretic to debate her own faith.",
    "An elven cartographer with a feathered quill — draws imagined lands at the edges of her maps to lure explorers to their doom.",
    "An elven general with a silvered breastplate — lets her soldiers believe she is immortal and hides every wound she takes.",
    "An elven minstrel with a harp on her back — steals lullabies from human mothers and passes them off as ancient elven songs.",
    "An elven apothecary with a quiet voice — quietly poisons the wells of villages that hunt her people and blames sickness.",
    "An elven duelist-turned-guard with a scarred brow — keeps the blade that killed her brother and polishes it every night.",
    "An elven weaver with a loom of spider-silk — spins a single thread of her own hair into every tapestry as a signature.",
    "An elven astronomer with a brass spyglass — has been watching a human astronomer through his own telescope for decades.",
    "An elven gardener of a royal estate — grafts stolen cuttings into the royal gardens as a private rebellion.",
    "An elven ambassador's aide with a satchel of scrolls — secretly forges her mistress's seal on letters she never sent.",
    "An elven ranger with a wolf-pelt cloak — has a mortal sibling she has never acknowledged and watches from a distance."
};

    private static string[] orcCharacterDetailsAndQuirks = new string[]
{
    "An orcish war chief scarred across one eye — collects delicate porcelain teacups and cries when one chips.",
    "An orcish shaman with bone beads in her hair — is secretly a vegetarian and blames it on a vision.",
    "An orcish gladiator with a championship belt — knits scarves backstage and donates them to the city's poor.",
    "An orcish smith with a hammer over one shoulder — forges a single perfect nail every year and buries it in a secret field.",
    "An orcish scout with a painted face — cannot read tracks at all and fakes it by watching birds.",
    "An orcish berserker with a chipped tusk — writes tender poetry about his mother and burns every page.",
    "An orcish warlord with a spiked pauldron — secretly sends grain to the human village he raided last winter.",
    "An orcish hunter with a bone-handled knife — refuses to kill any creature that looks him in the eye.",
    "An orcish brewer with a foaming tankard — waters down the ale for customers he dislikes and keeps a tally of their names.",
    "An orcish healer with a pouch of herbs — treats enemy wounded in secret and tells her clan they died.",
    "An orcish guard with a rusted halberd — has memorized every prisoner's name and slips them extra rations.",
    "An orcish chieftain's daughter with a war-paint stripe — secretly loves human opera and hums the arias when alone.",
    "An orcish shaman with a raven on his shoulder — the raven is his dead brother and he argues with it constantly.",
    "An orcish raider with a braided beard — keeps a hidden shrine to a human saint he adopted after a vision.",
    "An orcish blacksmith with a scorched apron — makes toys for children in secret and leaves them on doorsteps.",
    "An orcish gladiator with a scarred back — throws fights for coin to pay for his sister's escape from slavery.",
    "An orcish tracker with a wolf's-tooth necklace — has never actually killed a wolf and steals their kills instead.",
    "An orcish warlock with a smoky staff — made a pact to save his clan and now hides the price from everyone.",
    "An orcish cook with a cleaver on her belt — is a feared warrior who retired to feed orphans and lies about her past.",
    "An orcish envoy with a heavy iron torque — secretly corresponds with an enemy clan's matriarch in coded runes.",
    "An orcish drummer with a hide-bound drum — beats war-rhythms in his sleep and wakes the whole camp.",
    "An orcish mason with stone-dusted hands — carves the names of fallen enemies into a hidden wall as an act of respect.",
    "An orcish shaman with a bone flute — cannot actually perform magic and fakes every ritual with sleight of hand.",
    "An orcish warrior with a boar-tusk helm — secretly afraid of the sea and refuses any raid near the coast.",
    "An orcish chieftain with a wolf-pelt mantle — writes letters to his human counterpart proposing peace and burns them unsent.",
    "An orcish skald with a cracked voice — sings lullabies from a human village he destroyed and doesn't know why he remembers them.",
    "An orcish tanner with stained hands — keeps a pet rabbit in a hidden pen and feeds it the best greens.",
    "An orcish guard captain with a notched axe — lets prisoners escape on the night of the new moon and blames the dark.",
    "An orcish duelist with a scarred cheek — keeps a list of everyone who has ever beaten her and sends them gifts on the anniversary.",
    "An orcish elder with a walking staff — has outlived three chiefs and quietly steers the clan through dreams and omens."
};

    private static string[] orcTitles = new string[] { "Warrior", "Berserker", "Mercenary", "Sellsword" };
    private static string[] humanTitles = new string[] { "Noble", "Warrior", "Sellsword", "Wanderer", "Mercenary" };
    private static string[] elfTitles = new string[] {"Noble", "Poet", "Wanderer", "Mercenary", "Lord"};

    //private static string[] characterRaces = new string[] {"Human", "Orc", "Elf" };

    public enum CharacterRaces
    {
        TallHuman,
        ShortHuman,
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
        var randomRace = Random.Range(0, 4);
        if (randomRace == 0) return CharacterRaces.TallHuman;
        if (randomRace == 1) return CharacterRaces.ShortHuman;
        if (randomRace == 2) return CharacterRaces.Orc;
        return CharacterRaces.Elf;
    }

    public static bool DetermineVampirism()
    {
        return Random.Range(0, 11) == 1;
    }

    public static string GenerateTitle(string persona, bool vampire)
    {
        string name = "";
        string[] titleArray = persona.Split(" ");
        string firstPart = titleArray[1];
        string secondPart = titleArray[2];
        
        if (vampire) name += "Pale ";
        
        return name + char.ToUpper(firstPart[0]) + firstPart[1..] + " " + char.ToUpper(secondPart[0]) + secondPart[1..];
    }

    public static string GetRandomAmbienceHook()
    {
        return ambienceHooks[Random.Range(0, ambienceHooks.Length)];
    }

    public static string GetRandomSystemPersona(CharacterRaces cr)
    {
        if (cr ==  CharacterRaces.TallHuman || cr == CharacterRaces.ShortHuman) 
            return humanCharacterDetailsAndQuirks[Random.Range(0, humanCharacterDetailsAndQuirks.Length)];
        
        if (cr == CharacterRaces.Orc) return orcCharacterDetailsAndQuirks[Random.Range(0, orcCharacterDetailsAndQuirks.Length)];
        
        return elfCharacterDetailsAndQuirks[Random.Range(0, elfCharacterDetailsAndQuirks.Length)];
    }

    public static RPCharacterSO GenerateRandomCharacter()
    {
        RPCharacterSO character = ScriptableObject.CreateInstance<RPCharacterSO>();
        character.characterName = GenerateRandomFantasyName();
        character.characterRace = GenerateRandomRace();
        character.isVampire = DetermineVampirism();
        character.ambientHook = GetRandomAmbienceHook();
        character.llmSystemPersona = GetRandomSystemPersona(character.characterRace);
        character.titleOrVibe = GenerateTitle(character.llmSystemPersona, character.isVampire);
        
        return character;
    }
    
}
