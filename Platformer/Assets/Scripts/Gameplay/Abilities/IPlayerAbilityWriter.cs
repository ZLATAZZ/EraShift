using System.Collections.Generic;

namespace VVK.Gameplay.Abilities
{
    public interface IPlayerAbilityWriter
    {
        void SetAbilities(IEnumerable<PlayerAbilityType> abilityTypes);
        void Unlock(PlayerAbilityType abilityType);
        void Lock(PlayerAbilityType abilityType);
    }
}