using System;
using UnityEngine;
using VVK.Gameplay.Abilities.Pickups;

namespace VVK.Gameplay.Abilities
{
    [Serializable]
    public sealed class AbilityItemEntry
    {
        [SerializeField] private PlayerAbilityType _abilityType;
        [SerializeField] private AbilityPickup _pickupPrefab;

        public PlayerAbilityType AbilityType => _abilityType;
        public AbilityPickup PickupPrefab => _pickupPrefab;
    }
}