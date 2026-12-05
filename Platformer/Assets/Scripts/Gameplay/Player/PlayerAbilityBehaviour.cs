using UnityEngine;
using VVK.Gameplay.Abilities;
using VVK.Gameplay.Audio;
using Zenject;

namespace VVK.Gameplay.Player
{
    public abstract class PlayerAbilityBehaviour : MonoBehaviour, IPlayerMovementAbility
    {
        private IPlayerAbilityReader _abilityReader;

        protected PlayerMovementMotor Motor { get; private set; }
        protected IGameAudioPlayer AudioPlayer { get; private set; }

        [Inject]
        public void Construct(
            IPlayerAbilityReader abilityReader,
            PlayerMovementMotor motor,
            IGameAudioPlayer audioPlayer)
        {
            _abilityReader = abilityReader;
            Motor = motor;
            AudioPlayer = audioPlayer;
        }

        protected bool HasAbility(PlayerAbilityType abilityType)
        {
            return _abilityReader != null && _abilityReader.Has(abilityType);
        }

        public abstract void Tick(in PlayerAbilityExecutionContext context);

        public virtual void OnGrounded()
        {
        }
    }
}