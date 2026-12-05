using System;
using UnityEngine;

namespace VVK.Gameplay.Audio
{
    [Serializable]
    public sealed class GameAudioClipEntry
    {
        [SerializeField] private GameAudioId _id;
        [SerializeField] private AudioClip _clip;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        public GameAudioId Id => _id;
        public AudioClip Clip => _clip;
        public float Volume => _volume;
    }
}