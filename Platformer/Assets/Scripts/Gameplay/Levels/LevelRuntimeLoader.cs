using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Corpse;
using Zenject;

namespace VVK.Gameplay.Levels
{
    public sealed class LevelRuntimeLoader : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private Transform _levelParent;

        private LevelCatalog _levelCatalog;
        private ILevelSessionService _levelSessionService;
        private IPlayerAbilityWriter _playerAbilityWriter;
        private LevelPlayerPlacementService _playerPlacementService;
        private CorpseStorySpawner _corpseStorySpawner;
        private DiContainer _container;

        private GameObject _currentLevelInstance;

        [Inject]
        public void Construct(
            LevelCatalog levelCatalog,
            ILevelSessionService levelSessionService,
            IPlayerAbilityWriter playerAbilityWriter,
            LevelPlayerPlacementService playerPlacementService,
            CorpseStorySpawner corpseStorySpawner,
            DiContainer container)
        {
            _levelCatalog = levelCatalog;
            _levelSessionService = levelSessionService;
            _playerAbilityWriter = playerAbilityWriter;
            _playerPlacementService = playerPlacementService;
            _corpseStorySpawner = corpseStorySpawner;
            _container = container;
        }

        private void Start()
        {
            LoadLevel(_levelSessionService.SelectedLevelIndex);
        }

        public void LoadLevel(int levelIndex)
        {
            if (_levelCatalog.Count <= 0)
            {
                Debug.LogError("Cannot load level because level catalog is empty.", this);
                return;
            }

            int clampedIndex = Mathf.Clamp(levelIndex, 0, _levelCatalog.Count - 1);
            _levelSessionService.SetSelectedLevel(clampedIndex);

            LevelDefinition levelDefinition = _levelCatalog.GetLevel(clampedIndex);

            DestroyCurrentLevel();

            LevelRoot levelRoot = SpawnLevel(levelDefinition);

            if (levelRoot == null)
            {
                return;
            }

            ApplyLevelState(levelDefinition, levelRoot, clampedIndex);
        }

        private void DestroyCurrentLevel()
        {
            if (_currentLevelInstance == null)
            {
                return;
            }

            Destroy(_currentLevelInstance);
            _currentLevelInstance = null;
        }

        private LevelRoot SpawnLevel(LevelDefinition levelDefinition)
        {
            if (levelDefinition.LevelPrefab == null)
            {
                Debug.LogError($"Level '{levelDefinition.DisplayName}' has no level prefab assigned.", this);
                return null;
            }

            LevelRoot levelRoot = _container.InstantiatePrefabForComponent<LevelRoot>(
                levelDefinition.LevelPrefab,
                _levelParent);

            if (levelRoot == null)
            {
                Debug.LogError(
                    $"Level prefab '{levelDefinition.LevelPrefab.name}' does not contain {nameof(LevelRoot)}.",
                    this);

                return null;
            }

            _currentLevelInstance = levelRoot.gameObject;
            return levelRoot;
        }

        private void ApplyLevelState(
            LevelDefinition levelDefinition,
            LevelRoot levelRoot,
            int levelIndex)
        {
            _playerAbilityWriter.SetAbilities(levelDefinition.UnlockedAbilities);
            _playerPlacementService.PlacePlayerAt(levelRoot.PlayerSpawnPoint);
            _corpseStorySpawner.SpawnForLevel(levelRoot, levelIndex);
        }
    }
}