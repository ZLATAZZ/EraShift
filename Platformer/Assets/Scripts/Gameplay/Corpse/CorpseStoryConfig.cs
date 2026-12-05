using System.Collections.Generic;
using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Abilities.Pickups;

namespace VVK.Gameplay.Corpse
{
    [CreateAssetMenu(
        fileName = "CorpseStoryConfig",
        menuName = "VVK/Gameplay/Corpse/Corpse Story Config",
        order = 1)]
    public sealed class CorpseStoryConfig : ScriptableObject
    {
        [Header("Corpse")]
        [SerializeField] private CorpseView _corpsePrefab;

        [Header("Ability Items")]
        [SerializeField] private List<AbilityItemEntry> _abilityItems = new();

        [Header("Level Story")]
        [SerializeField] private List<CorpseStoryLevelEntry> _levelEntries = new();

        private Dictionary<PlayerAbilityType, AbilityPickup> _pickupLookup;
        private Dictionary<int, CorpseStoryLevelEntry> _levelEntryLookup;

        public CorpseView CorpsePrefab => _corpsePrefab;

        public bool TryGetLevelEntry(int levelIndex, out CorpseStoryLevelEntry levelEntry)
        {
            EnsureLookups();
            return _levelEntryLookup.TryGetValue(levelIndex, out levelEntry);
        }

        public bool TryGetFinishAbilityForLevel(int levelIndex, out PlayerAbilityType abilityType)
        {
            EnsureLookups();

            if (_levelEntryLookup.TryGetValue(levelIndex, out CorpseStoryLevelEntry levelEntry))
            {
                abilityType = levelEntry.FinishAbilityItem;
                return true;
            }

            abilityType = default;
            return false;
        }

        public bool TryGetPickupPrefab(PlayerAbilityType abilityType, out AbilityPickup pickupPrefab)
        {
            EnsureLookups();

            if (!_pickupLookup.TryGetValue(abilityType, out pickupPrefab))
            {
                pickupPrefab = null;
                return false;
            }

            return pickupPrefab != null;
        }

        private void EnsureLookups()
        {
            if (_pickupLookup != null && _levelEntryLookup != null)
            {
                return;
            }

            _pickupLookup = new Dictionary<PlayerAbilityType, AbilityPickup>();
            _levelEntryLookup = new Dictionary<int, CorpseStoryLevelEntry>();

            foreach (AbilityItemEntry entry in _abilityItems)
            {
                if (entry == null || entry.PickupPrefab == null)
                {
                    continue;
                }

                _pickupLookup[entry.AbilityType] = entry.PickupPrefab;
            }

            foreach (CorpseStoryLevelEntry entry in _levelEntries)
            {
                if (entry == null)
                {
                    continue;
                }

                _levelEntryLookup[entry.LevelIndex] = entry;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _pickupLookup = null;
            _levelEntryLookup = null;
        }
#endif
    }
}