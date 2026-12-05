using System.Collections.Generic;

namespace VVK.Gameplay.Abilities
{
    public sealed class PlayerAbilityService : IPlayerAbilityReader, IPlayerAbilityWriter
    {
        private readonly HashSet<PlayerAbilityType> _abilities = new();

        public bool Has(PlayerAbilityType abilityType)
        {
            return _abilities.Contains(abilityType);
        }

        public void SetAbilities(IEnumerable<PlayerAbilityType> abilityTypes)
        {
            _abilities.Clear();

            if (abilityTypes == null)
            {
                return;
            }

            foreach (PlayerAbilityType abilityType in abilityTypes)
            {
                _abilities.Add(abilityType);
            }
        }

        public void Unlock(PlayerAbilityType abilityType)
        {
            _abilities.Add(abilityType);
        }

        public void Lock(PlayerAbilityType abilityType)
        {
            _abilities.Remove(abilityType);
        }
    }
}