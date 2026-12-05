using UnityEngine;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerAbilityRunner : MonoBehaviour
    {
        [Header("Abilities")]
        [SerializeField] private PlayerAbilityBehaviour[] _abilities = new PlayerAbilityBehaviour[0];

        private void Awake()
        {
            if (_abilities == null)
            {
                _abilities = new PlayerAbilityBehaviour[0];
            }
        }

        public void Tick(in PlayerAbilityExecutionContext context)
        {
            for (int i = 0; i < _abilities.Length; i++)
            {
                if (_abilities[i] == null)
                {
                    continue;
                }

                _abilities[i].Tick(context);
            }
        }

        public void NotifyGrounded()
        {
            for (int i = 0; i < _abilities.Length; i++)
            {
                if (_abilities[i] == null)
                {
                    continue;
                }

                _abilities[i].OnGrounded();
            }
        }
    }
}