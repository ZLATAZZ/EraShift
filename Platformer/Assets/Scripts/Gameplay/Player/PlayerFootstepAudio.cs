using UnityEngine;
using VVK.Gameplay.Audio;
using VVK.Gameplay.Input;
using Zenject;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerFootstepAudio : MonoBehaviour
    {
        [Header("Footsteps")]
        [SerializeField, Min(0.05f)] private float _walkStepInterval = 0.45f;
        [SerializeField, Min(0.05f)] private float _runStepInterval = 0.28f;
        [SerializeField, Min(0f)] private float _movementInputThreshold = 0.01f;

        private IGameAudioPlayer _audioPlayer;
        private float _nextStepTime;

        [Inject]
        public void Construct(IGameAudioPlayer audioPlayer)
        {
            _audioPlayer = audioPlayer;
        }

        public void Tick(PlayerInputState input, bool isGrounded, Vector3 position)
        {
            if (!isGrounded)
            {
                return;
            }

            if (input.Move.sqrMagnitude <= _movementInputThreshold)
            {
                return;
            }

            if (Time.time < _nextStepTime)
            {
                return;
            }

            _audioPlayer?.PlayAt(GameAudioId.Steps, position);

            float interval = input.RunHeld
                ? _runStepInterval
                : _walkStepInterval;

            _nextStepTime = Time.time + interval;
        }
    }
}