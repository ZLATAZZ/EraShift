using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Abilities.Pickups;
using VVK.Gameplay.Levels;
using Zenject;

namespace VVK.Gameplay.Corpse
{
    public sealed class CorpseStorySpawner : MonoBehaviour
    {
        private DiContainer _container;
        private CorpseStoryConfig _config;

        [Inject]
        public void Construct(DiContainer container, CorpseStoryConfig config)
        {
            _container = container;
            _config = config;
        }

        public void SpawnForLevel(LevelRoot levelRoot, int levelIndex)
        {
            if (levelRoot == null)
            {
                Debug.LogError("Cannot spawn corpse story because level root is null.", this);
                return;
            }

            if (_config == null)
            {
                Debug.LogError("Cannot spawn corpse story because config is not assigned.", this);
                return;
            }

            if (_config.CorpsePrefab == null)
            {
                Debug.LogError("Cannot spawn corpse story because corpse prefab is not assigned.", this);
                return;
            }

            CorpseSpawnPointMarker spawnPoints = levelRoot.CorpseSpawnPointMarker;

            if (spawnPoints == null)
            {
                Debug.LogError("Cannot spawn corpse story because corpse spawn point marker is missing.", levelRoot);
                return;
            }

            Transform runtimeRoot = levelRoot.RuntimeObjectsRoot;

            SpawnCorpse(spawnPoints.StartSpawnPoint, runtimeRoot);

            CorpseView finishCorpse = SpawnCorpse(
                spawnPoints.FinishSpawnPoint,
                runtimeRoot);

            if (finishCorpse != null)
            {
                SpawnFinishItem(finishCorpse, levelIndex, runtimeRoot);
            }
        }

        private CorpseView SpawnCorpse(Transform spawnPoint, Transform parent)
        {
            if (spawnPoint == null)
            {
                Debug.LogError("Cannot spawn corpse because spawn point is null.", this);
                return null;
            }

            return _container.InstantiatePrefabForComponent<CorpseView>(
                _config.CorpsePrefab,
                spawnPoint.position,
                spawnPoint.rotation,
                parent);
        }

        private void SpawnFinishItem(CorpseView corpse, int levelIndex, Transform parent)
        {
            if (!_config.TryGetLevelEntry(levelIndex, out CorpseStoryLevelEntry levelEntry))
            {
                Debug.LogWarning($"No corpse story entry configured for level index {levelIndex}.", this);
                return;
            }

            AbilityPickup pickupPrefab = ResolvePickupPrefab(levelEntry);

            if (pickupPrefab == null)
            {
                Debug.LogWarning($"No pickup prefab resolved for level index {levelIndex}.", this);
                return;
            }

            Transform itemSocket = corpse.ItemSocket;

            if (itemSocket == null)
            {
                Debug.LogError("Cannot spawn finish item because corpse item socket is missing.", corpse);
                return;
            }

            AbilityPickup pickup = _container.InstantiatePrefabForComponent<AbilityPickup>(
                pickupPrefab,
                itemSocket.position,
                itemSocket.rotation,
                parent);

            InitializePickup(pickup, levelEntry);
        }

        private AbilityPickup ResolvePickupPrefab(CorpseStoryLevelEntry levelEntry)
        {
            if (levelEntry.CompleteGameAfterPickup)
            {
                if (levelEntry.FinishPickupPrefabOverride != null)
                {
                    return levelEntry.FinishPickupPrefabOverride;
                }

                Debug.LogWarning(
                    $"Level {levelEntry.LevelIndex} is marked as game completion, but finish pickup prefab override is missing.",
                    this);

                return null;
            }

            PlayerAbilityType abilityType = levelEntry.FinishAbilityItem;

            if (!_config.TryGetPickupPrefab(abilityType, out AbilityPickup pickupPrefab))
            {
                Debug.LogWarning($"No pickup prefab configured for ability '{abilityType}'.", this);
                return null;
            }

            return pickupPrefab;
        }

        private static void InitializePickup(
            AbilityPickup pickup,
            CorpseStoryLevelEntry levelEntry)
        {
            if (pickup == null)
            {
                return;
            }

            if (levelEntry.CompleteGameAfterPickup)
            {
                pickup.InitializeGameCompletion();
                return;
            }

            pickup.Initialize(levelEntry.FinishAbilityItem);
        }
    }
}