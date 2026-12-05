using System;
using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Abilities.Pickups;

namespace VVK.Gameplay.Corpse
{
    [Serializable]
    public sealed class CorpseStoryLevelEntry
    {
        [SerializeField] private int _levelIndex;
        [SerializeField] private PlayerAbilityType _finishAbilityItem;

        [Header("Final Level")]
        [SerializeField] private bool _completeGameAfterPickup;
        [SerializeField] private AbilityPickup _finishPickupPrefabOverride;

        public int LevelIndex => _levelIndex;
        public PlayerAbilityType FinishAbilityItem => _finishAbilityItem;
        public bool CompleteGameAfterPickup => _completeGameAfterPickup;
        public AbilityPickup FinishPickupPrefabOverride => _finishPickupPrefabOverride;
    }
}