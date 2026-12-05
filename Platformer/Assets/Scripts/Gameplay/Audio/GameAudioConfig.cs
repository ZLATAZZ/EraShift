using System.Collections.Generic;
using UnityEngine;

namespace VVK.Gameplay.Audio
{
    [CreateAssetMenu(
        fileName = "GameAudioConfig",
        menuName = "VVK/Gameplay/Audio/Game Audio Config",
        order = 1)]
    public sealed class GameAudioConfig : ScriptableObject
    {
        [SerializeField] private List<GameAudioClipEntry> _clips = new();

        private Dictionary<GameAudioId, GameAudioClipEntry> _lookup;

        public bool TryGetClip(GameAudioId id, out AudioClip clip, out float volume)
        {
            EnsureLookup();

            if (!_lookup.TryGetValue(id, out GameAudioClipEntry entry) || entry.Clip == null)
            {
                clip = null;
                volume = 1f;
                return false;
            }

            clip = entry.Clip;
            volume = entry.Volume;
            return true;
        }

        private void EnsureLookup()
        {
            if (_lookup != null)
            {
                return;
            }

            _lookup = new Dictionary<GameAudioId, GameAudioClipEntry>();

            foreach (GameAudioClipEntry entry in _clips)
            {
                if (entry == null)
                {
                    continue;
                }

                _lookup[entry.Id] = entry;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _lookup = null;
        }
#endif
    }
}