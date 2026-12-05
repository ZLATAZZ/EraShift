using UnityEngine;

namespace VVK.Gameplay.Audio
{
    public interface IGameAudioPlayer
    {
        void Play(GameAudioId id);
        void PlayAt(GameAudioId id, Vector3 position);
    }
}