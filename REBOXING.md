# Model-only reboxing of the original EraShift project

## Goal and scope

Preserve the **original complete EraShift game architecture**, serialized level progression, ability unlocks, checkpoints, transition logic, settings, save/load, Zenject wiring, and **original UI images/layout**, while replacing potentially non-redistributable 3D model/texture sources with new Unity primitive-based meshes/materials.

**No files under `Assets/Scripts/` need to be rewritten.** The added code lives only under `Assets/Editor/PublicReboxing/`. The standalone `PublicShowcase` experiment was removed, and the original `Assets/Scenes`, `Assets/Prefabs`, `Assets/AssetStore/Prefabs`, Build Settings and `Assets/Visuals/Images` are restored.

**Current status: not yet converted or tested in Unity.** The conversion code is present for a reproducible Editor run, but GitHub tooling alone cannot execute the Unity Editor. Do not represent this branch as a working primitive rebox until its generated prefabs and scenes have been validated.

## Procedure for the project maintainer

1. Preserve a FULL private original copy of the Unity project with its licensed Asset Store packages and original `.meta` files.
2. For the existing private cleanup branch, pull the latest commit, open `Platformer/` in Unity **6000.3.9f1**, then run **Tools > EraShift > Restore original models locally (private checkout)**. This restores missing original model/texture files and their exact .meta GUIDs from the existing local Git commit `4afa03aaf00721b086957f1b5a0c84cb7ff7d29a`. It restores only ignored paths, never overwrites existing files, never stages them, and does not fetch from the network. The converter also offers this action when sources are missing. A shallow clone without that commit must fetch the original private history or use a complete licensed backup. Do not force-add any original sources. Wait for Unity's import to finish before proceeding.
3. Run **Tools > EraShift > Rebox original models to Unity primitives**. The tool opens authored prefabs in isolated Prefab editing contexts, converts authored prefab dependencies before their consumers, unpacks restricted outermost model instances, and saves replacement assets under `Assets/PublicPlaceholders/` (meshes and materials). It also processes the original `MainMenu` and `MainGame` scenes.
4. Run **Tools > EraShift > Report remaining restricted asset dependencies** and inspect the Console. This scans resolved dependencies and missing GUIDs in authored YAML (including intentionally excluded audio references). It cannot certify every asset's license and does not remove unknown references automatically.
5. TEST the actual original game: menu UI, all five level prefabs, spawn points, moving platforms, obstacles, ability pickups, NPC behaviour, collisions, checkpoints, teleport target detection, finish triggers, transitions, progress/save, and build.
6. Retain the **same source C# files**, original team UI images and their original `.meta` GUID files. Do not commit the original third-party `.fbx`, texture, material or package folders to a new public repository.
7. Only after tests and all dependency checks pass, publish the cleaned current tree from a **new root Git commit**. The staging branch alone does not remove licensed files from old Git history.

## Troubleshooting the missing original models dialog

The cleanup branch intentionally excludes the model folders. The dialog was expected on a clean checkout: Unity cannot reconstruct deleted nested prefab hierarchies merely by ignoring missing GUIDs. Restore sources **locally**, then re-run conversion. The restored packages are temporary maintainer inputs, not public output. A mismatched or partially imported package must be repaired from the original backup if the preflight reports missing source GUIDs. The converter does not automatically delete the source packages; remove them only from the working copy after review, then audit and test again. Do not publish the staging branch/history.

## Implementation and limitations

- Unity's `PrefabUtility.UnpackPrefabInstance` with `OutermostRoot` resolves restricted outermost model instances; authored prefab links are not deliberately flattened. The converter checks nested source GUIDs before saving and processes authored prefab dependencies first. Unpacking and overwriting a prefab can still change its internal Unity file IDs. **Check serialized references to components and root objects after conversion.**
- For restricted `MeshFilter` meshes, the tool uses the bounds of the source model for approximate geometry size/offset but uses **only builtin primitive triangles**, never source mesh vertices or UVs.
- Meshes and materials have six colour families (stone, slate, cyan, steel, moss, copper). It changes visual Renderers and existing MeshFilters, not gameplay controller classes.
- Restricted MeshCollider components retain their type and serialized references, but their shared meshes become approximation cubes. This may change collisions and traversal; manual inspector review may be needed. Visual primitives can never guarantee the same play space as the original mesh.
- For SkinnedMeshRenderer, the tool preserves the component but replaces its visible geometry with a static primitive child. Animator controllers are not silently changed. Any licensed controller left referenced is reported for separate review, because animation events may affect gameplay.
- ScriptableObject references, external asset clips, unusual particle renderers and nested model components can still depend on source assets. The audit reports recognized restricted asset paths but is not a full functional correctness test.
- The Editor tool overwrites scene/prefab serialized files only in the working copy. It **does not** independently solve source audio copyright.
- The original team UI images (`Assets/Visuals/Images/`) are not edited.

Official Unity references: [PrefabUtility.UnpackPrefabInstance](https://docs.unity3d.com/ScriptReference/PrefabUtility.UnpackPrefabInstance.html), [PrefabUtility.LoadPrefabContents](https://docs.unity3d.com/ScriptReference/PrefabUtility.LoadPrefabContents.html), [AssetDatabase.GetDependencies](https://docs.unity3d.com/ScriptReference/AssetDatabase.GetDependencies.html).
