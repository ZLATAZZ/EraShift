using System.Collections.Generic;
using UnityEngine;
using VVK.Gameplay.Abilities;

namespace VVK.Gameplay.Levels
{
    [System.Serializable]
    public sealed class LevelDefinition
    {
        [Header("Display")]
        [SerializeField] private string _displayName;

        [TextArea]
        [SerializeField] private string _displayInstructions;

        [SerializeField] private string _mechanicName;
        [SerializeField] private Sprite _previewSprite;
        [SerializeField] private Sprite _lockedPreviewSprite;

        [Header("Runtime")]
        [SerializeField] private GameObject _levelPrefab;
        [SerializeField] private List<PlayerAbilityType> _unlockedAbilities = new();

        public string DisplayName => _displayName;
        public string DisplayInstructions => _displayInstructions;
        public string MechanicName => _mechanicName;

        public Sprite PreviewSprite => _previewSprite;
        public Sprite LockedPreviewSprite => _lockedPreviewSprite != null
            ? _lockedPreviewSprite
            : _previewSprite;

        public GameObject LevelPrefab => _levelPrefab;
        public IReadOnlyList<PlayerAbilityType> UnlockedAbilities => _unlockedAbilities;
    }
}