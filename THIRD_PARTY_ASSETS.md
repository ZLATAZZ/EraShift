# Original EraShift third-party 3D assets

The original EraShift scenes, gameplay code, prefab configurations, and UI images are kept in the source tree. The following **third-party raw models** are excluded from the public tree because normal Asset Store usage rights do not grant blanket permission to redistribute original package files.

The [original playable game](https://zlatazuieva.itch.io/era-shift) is distributed separately.

## Asset Store package inventory

Paths are relative to the `Platformer/` Unity project folder. Recipients need their own Asset Store entitlement. Some exact listing/version information is unverified; never substitute a similarly named pack without checking GUID compatibility.

| Imported package | Original local path | Publisher/source |
|---|---|---|
| 3D Sprite Sci-Fi Props | `Assets/AssetStore/3D Sprite Sci-Fi Props/` | [Oiva Kahri, Unity Asset Store](https://assetstore.unity.com/packages/3d/props/3d-sprite-sci-fi-props-246349) |
| 3D Stylized Goblin(animations+) | `Assets/AssetStore/3D Stylized Goblin(animations+)/` | [MateeNka, Unity Asset Store](https://assetstore.unity.com/packages/3d/characters/humanoids/3d-stylized-goblin-animations-252473) |
| Low Poly Casual Angel Wing | `Assets/AssetStore/Low Poly Casual Angel Wing/` | [Revereel Studio, Unity Asset Store](https://assetstore.unity.com/packages/3d/props/clothing/accessories/low-poly-casual-angel-wing-287919) |
| Low Poly Casual Sci-Fi Jet Pack | `Assets/AssetStore/Low Poly Casual Sci-Fi Jet Pack/` | Revereel Studio; exact Unity Asset Store listing **not confirmed** |
| Medieval props | `Assets/AssetStore/Medieval props/` | [Lukas Bobor, Unity Asset Store](https://marketplace.unity.com/packages/3d/props/medieval-props-41540) |
| MedievalTavernPack | `Assets/AssetStore/MedievalTavernPack/` | [3DeLucas, Unity Asset Store](https://assetstore.unity.com/packages/3d/props/furniture/medieval-tavern-pack-112546) |
| Sci-FiPistol01 | `Assets/AssetStore/Sci-FiPistol01/` | Exact package listing/publisher **not confirmed** |
| Stylized Boots | `Assets/AssetStore/Stylized Boots/` | Original pack includes `Stylized Asset License.pdf`; applicable terms need manual verification |
| VFXPACK_FIRE_WALLCOEUR | `Assets/AssetStore/VFXPACK_FIRE_WALLCOEUR/` | Exact package listing/publisher **not confirmed** |
| _Creepy_Cat | `Assets/AssetStore/_Creepy_Cat/` | Original package readme references [Creepy Cat's Asset Store publisher page](https://assetstore.unity.com/publishers/9029); raw source redistribution rights not confirmed |

## Other source models or textures excluded pending rights verification

| Original directory | Content |
|---|---|
| `Assets/Models/` | Medieval props and furniture FBX files and source textures |
| `Assets/Visuals/Textures/` | Original character texture maps |
| `Assets/Prototype/Corpse.fbx` | Corpse source character mesh |

**The project's UI images are retained:** `Assets/Visuals/Images/` is intentionally included. The project owner confirmed these were not from the Unity Asset Store. They are **not replaced** by the model converter.

Original music and SFX under `Assets/Audio/` remain excluded. Four music tracks and ten sound effects are replaced by newly generated silent PCM WAV clips under `Assets/PublicPlaceholders/Audio/`, using the original AudioClip GUIDs. No third-party recordings are included; audio code and configuration remain unchanged. See [audio placeholder notes](Platformer/Assets/PublicPlaceholders/Audio/README.md).

Zenject and LeanTween remain included with their MIT/BSD license notices. A third-party dependency's open license does not relicense the whole team's project.

## How primitive reboxing works

See [REBOXING.md](REBOXING.md). In the private staging checkout, the menu **Tools > EraShift > Restore original models locally (private checkout)** restores missing ignored originals and their .meta files from local Git history, without adding them to the Git index. The Editor tool requires the full original licensed project when it first runs, because Unity must be able to resolve and unpack nested Prefab contents. It creates *new primitive mesh geometry* and materials from Unity's own built-in resources, not copies of original art assets. It saves results into the **same authored scenes and prefab paths** so the original level and UI logic remains wired.

**This has not yet been executed or tested inside Unity.** A plain clean clone still lacks the source packages and may show missing prefab/model import errors. The former public Git history still includes earlier imported assets, so a separate clean-history publication is required after validation.
