# Tavern Talk — 2D Paper-Doll & Local LLM Roleplaying Game

A 2D Unity roleplaying and visual novel game set in a simple sword-and-sorcery world. Players customize their character using a modular 12-layer paper-doll system and engage in open-ended, MMO-style text roleplay powered locally by **Ollama** (`llama3.2`)—requiring no internet connection or cloud API keys.

---

## Features

* **12-Layer Modular Paper-Doll Creator:**
  * Customize body variants, eyes, eyebrows, mouth, underwear, footwear, bottoms, tops, outerwear, split front/back hairstyles, head accessories, and hand accessories.
  * Independent color tinting for skin, eyes, hair, and outfits using neutral/grayscale base sprites.
  * Shared `WardrobeDatabaseSO` ScriptableObject syncs character visuals seamlessly between the `MainMenu` creator and the `ConanRPHub` gameplay stage.
* **Local Offline AI Roleplay (`Ollama`):**
  * Connects directly to a local Ollama server (`http://localhost:11434/api/chat`) using `UnityWebRequest`.
  * Dynamically injects both the NPC's `RPCharacterSO` persona/ambient observation hook and the player's custom name, title, and appearance description into the LLM system prompt.
  * Supports MMO-style text formatting (`*emotes*` rendered in warm gold italics alongside `"spoken dialogue"`).
* **Dual-Portrait Stage UI:**
  * Displays the player's customized character on the left, the active NPC on the right, and a scrollable `CenterChatPanel` log in the center with subtle procedural portrait sway and reaction hops.

---

## Architecture & Key Scripts

| Script / Asset | Role |
| :--- | :--- |
| `PlayerCharacterProfile.cs` | Serializable data model storing the player's RP bio, 12 layer indices, and color tints across scenes (`CurrentPlayerProfile`). |
| `PaperDollLayerGroup.cs` | Component attached to character portrait UI containers holding ordered `Image` references from `backHairLayer` to `handAccessoryLayer`. |
| `WardrobeDatabaseSO.cs` | `ScriptableObject` holding all sprite pools and `HairstylePair` entries, with `ApplyProfileToDoll()` to render profiles onto any portrait. |
| `CharacterCreatorController.cs` | Manages the `MainMenu` character creator cyclers, color swatches, live preview updates, and transition into `ConanRPHub`. |
| `PlayerPortraitLoader.cs` | Attached to the left-side portrait in `ConanRPHub` to dress the player's paper-doll on scene load. |
| `CenterRPChatController.cs` | Manages the center `ScrollRect` chat log, formatted rich-text output, conversation history, and local Ollama HTTP requests. |
| `RPCharacterSO.cs` | `ScriptableObject` defining an NPC's name, vibe, opening ambient action, and hidden LLM system persona. |

---

## Prerequisites & Setup

### 1. Local AI Setup (Ollama)
1. Download and install **Ollama** for Windows from [ollama.com/download](https://ollama.com/download).
2. Open a terminal or PowerShell and pull the default model (~2.0 GB):
   ```bash
   ollama pull llama3.2
