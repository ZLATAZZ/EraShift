# Era Shift

**Era Shift** is a short university 3D platformer project focused on progressive movement abilities, level-based gameplay, and a gradual medieval-to-sci-fi visual style.

The project was created as a team project at **Vilnius Business College**.  
My main focus was gameplay programming, system integration, progression logic, settings, UI flow, and final build preparation.

https://github.com/user-attachments/assets/ff50192a-f1eb-4ce7-9f85-363803bd4a44

---

## Table of Contents

- [My Contribution](#my-contribution)
- [Project Overview](#project-overview)
- [Main Features](#main-features)
- [Controls](#controls)
- [Technical Implementation](#technical-implementation)
- [Architecture Notes](#architecture-notes)
- [Example System Flows](#example-system-flows)
- [Unity Version](#unity-version)
- [Visual and Gameplay Design](#visual-and-gameplay-design)
- [Team](#team)
- [Status](#status)
- [Built With](#built-with)
- [Model replacement and publication](#model-replacement-and-publication)
- [How to Run](#how-to-run)
- [Notes](#notes)
- [Asset dependencies](THIRD_PARTY_ASSETS.md)
- [Reboxing procedure](REBOXING.md)

---

## My Contribution

My main responsibilities in this project were:

- Gameplay systems programming
- Player movement and ability integration
- Level progression and runtime level flow
- Save/load progression system
- Settings system and audio volume integration
- UI systems integration
- Zenject dependency setup
- Final project assembly, testing, bug fixing, and build preparation

The project was developed as a team project, but my main technical work was focused on making separate gameplay, UI, progression, audio, and scene systems work together as one complete playable flow.

---

## Project Overview

**Era Shift** is a first-person 3D platformer where the player progresses through several levels and unlocks new movement abilities.

The game starts with basic movement and gradually introduces:

- Double jump
- Hover
- Air dash
- Teleport

Each ability is introduced through level progression and represented as a physical object in the game world.

The visual direction also changes during progression. The first levels are more medieval, later levels introduce sci-fi elements, and the final levels combine both styles into a hybrid medieval/sci-fi environment.

The goal of the project was not only to create isolated gameplay mechanics, but to connect them into a complete small game flow:

```text
Main Menu
→ Level Selection
→ Runtime Level Loading
→ Ability Progression
→ Checkpoints and Respawn
→ Level Transitions
→ Saved Progress
→ Final Completion
```

---

## Main Features

- First-person 3D platforming
- Progressive movement abilities
- Level-based gameplay structure
- Ability pickups and environmental storytelling
- Checkpoints and respawn system
- Moving platforms and hazards
- Main menu and level selection
- Persistent progress using JSON save data
- Settings menu:
  - Mouse sensitivity
  - Camera field of view
  - Music volume
  - SFX volume
- Pause menu with return to main menu
- Audio system with configurable sound effects
- Level transition screens with level instructions
- Final game completion flow

---

## Controls

| Action | Input |
|---|---|
| Move | WASD |
| Look Around | Mouse |
| Sprint | Shift |
| Jump / Double Jump | Space |
| Hover | E |
| Air Dash | Q |
| Teleport Aim | Right Mouse Button |
| Pause / Cancel Teleport Aim | Esc |

---

## Technical Implementation

The project uses a service-based architecture with **Zenject** dependency injection.

Main technical systems include:

### Input

- Uses Unity's Input System.
- `GameInputReader` reads player input and exposes it as a structured input state.
- Gameplay systems do not directly read input from Unity APIs.

### Player Abilities

- `PlayerAbilityService` stores currently unlocked abilities.
- Abilities are introduced through level progression.
- Individual ability behaviours handle specific mechanics such as double jump, hover, air dash, and teleport.
- Ability pickups unlock new movement options.

### Level Progression

- `LevelCatalog` stores level configuration.
- `LevelRuntimeLoader` loads level prefabs at runtime.
- `LevelFlowController` controls level completion, transitions, and final game flow.
- `LevelCompletionController` updates progression when a level is completed.

### Save / Load

- `GameProgressService` tracks unlocked levels.
- `JsonGameProgressStorage` stores progression using JSON.
- Progress persists between game sessions.

### Settings

- `GameSettingsService` stores player settings.
- Settings are saved independently from progress.
- Settings include mouse sensitivity, camera FOV, music volume, and SFX volume.
- Audio volume is applied through Unity Audio Mixer.

### Audio

- `GameAudioConfig` stores configured sound effects.
- `GameAudioPlayer` handles sound playback.
- `AudioMixerVolumeController` applies saved music and SFX volume settings.

### UI Flow

- Main menu
- Level selection
- Settings panel
- Pause menu
- Transition screens
- Final completion screen

### Scene Loading

- Scene loading is abstracted through `ISceneLoader`.
- Gameplay systems do not call `SceneManager.LoadScene` directly.

---

## Architecture Notes

The project was structured to avoid putting all gameplay logic into one large controller.

Examples of separated responsibilities:

- Player movement is separated from ability logic.
- Ability unlocking is handled by a dedicated ability service.
- Save/load logic is separated from UI.
- Scene loading is abstracted through `ISceneLoader`.
- Audio playback is handled through a configurable audio system.
- Settings are saved and applied through services.
- Level configuration is stored separately from level flow logic.
- Corpse and ability item spawning are handled by a dedicated story spawner.

This structure made the project easier to test, extend, and debug.

---

## Example System Flows

### Ability Unlocking Flow

```text
Player reaches corpse object
→ Ability pickup is collected
→ PlayerAbilityService unlocks ability
→ LevelFlowController completes current level
→ GameProgressService saves progress
→ Next level becomes available
```

### Settings Flow

```text
Settings UI
→ GameSettingsService
→ JSON storage
→ AudioMixerVolumeController / CameraFovController / PlayerLook
```

### Level Flow

```text
LevelCatalog
→ LevelRuntimeLoader
→ LevelFlowController
→ LevelCompletionController
→ GameProgressService
```

---

## Unity Version

Developed and tested with:

```text
Unity 6000.3.9f1
```
---

## Visual and Gameplay Design

The visual style is based on a gradual transition from medieval environments to sci-fi environments.

The medieval parts use stone structures, fire, ruins, and classic physical hazards.  
The sci-fi parts use metal, toxic hazards, industrial elements, and technological props.

This contrast supports the main gameplay idea: as the player unlocks more advanced movement abilities, the world also becomes more technologically advanced and visually hybrid.

Ability items are represented as physical objects in the world:

| Ability | Visual Object |
|---|---|
| Double Jump | Winged boots |
| Hover | Wings |
| Air Dash | Jetpack |
| Teleport | Teleport gun |

Corpses, objects, and hazards are used as environmental storytelling elements.  
They help explain where abilities come from and make the level progression feel more connected to the game world.

---

## Team

- **Zlata Zuieva** — Developer / Team Lead
- **Deimantas Lapiniauskas** — UI/UX Designer
- **Dominykas Janeliūnas** — Level Designer

---

## Status

This is a completed university project / portfolio prototype. The current public-source migration still requires its Unity model-conversion pass and validation.

Current version includes:

- Playable Windows build
- Complete level flow
- Ability progression
- Saved progression
- Settings menu
- Pause menu
- Final game completion
- itch.io release page
- Gameplay demo video

---

## Built With

- Unity
- C#
- Zenject
- Unity Input System
- TextMeshPro
- Unity Audio Mixer

---

## Model replacement and publication

**The original EraShift gameplay system is preserved.** This edition is intended to keep the same movement, double jump, hover, dash, teleport, original level progression, Zenject architecture, scene loading, save/load, settings, and UI. No production C# script is intentionally changed.

The original `Assets/Scenes/`, `Assets/Prefabs/`, custom `Assets/AssetStore/Prefabs/`, `LevelCatalog` and Build Settings are restored to their original locations. **The non–Asset Store team UI images in `Assets/Visuals/Images/` are included with their original .meta files**. The UI is not replaced by placeholders.

**Status:** the editor-only *model reboxing tool is implemented but has not been executed in Unity*. Until it is run against the complete original project (with licensed model imports), the clean source checkout may show missing nested prefab and model references. This branch is **not yet a fully playable standalone source**.

### Play the finished original game

Download the original Windows build on [itch.io](https://zlatazuieva.itch.io/era-shift). Extract the ZIP and run `Era Shift.exe`.

### Generate original-scene placeholders (maintainer workflow)

In a **private working copy** of this branch (Unity 6000.3.9f1), first run **Tools > EraShift > Restore original models locally (private checkout)**. This restores missing source files and original .meta GUIDs from the existing local original commit, only into ignored paths. It does not stage or publish the packages. Alternatively use a complete licensed original backup. After Unity finishes importing, run:

**Tools > EraShift > Rebox original models to Unity primitives**

The tool uses Unity's Prefab API to unpack restricted nested model instances *while the source assets are still available*, then builds **new meshes using built-in cube/sphere/capsule/cylinder vertices** fitted approximately to the old model bounds. It generates replacement URP materials and saves the authored level prefabs/scenes **at their original paths** without altering gameplay C# or UI images.

Run **Tools > EraShift > Report remaining restricted asset dependencies**. Any remaining dependencies or missing serialized GUIDs must be reviewed. The replacement of MeshCollider meshes with approximate cubes, skinned characters, animations, VFX, and direct object references needs a functional test. Do not remove the original imported packages until the conversion and five-level playthrough are successful.

The full step-by-step workflow and its limitations are in [REBOXING.md](REBOXING.md). The original external model links are in [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md).

### Release and licensing

The standard [Unity Asset Store EULA](https://unity.com/legal/as-terms) generally permits models embedded in finished games, but not unrestricted redistribution of raw model/texture packages. Original FBX and textures therefore stay out of public source. Original source audio remains excluded. This edition includes 14 newly generated silent PCM WAV placeholders under `Platformer/Assets/PublicPlaceholders/Audio/`, preserving the existing AudioClip GUIDs, audio configuration, mixer and gameplay scripts. No external audio is required. See the [audio placeholder notes](Platformer/Assets/PublicPlaceholders/Audio/README.md).

**History warning:** this staging branch has old commits with source assets. Once the converted edition is tested, export its **current files without Git history**, create a new repository from a fresh root commit, and publish that new history. Do not consider merging this PR into public `main` to be a history-clean release.

---

## Notes

This is a university **team** game. Team-owned UI images are retained on the owner's statement that they were not sourced from the Unity Asset Store; confirm any additional team redistribution rights if applicable.

**Release gate:** real Unity conversion, unresolved-dependency audit, menu/UI tests, all five playable levels, build verification, and a fresh clone must pass before this edition can be claimed ready.
