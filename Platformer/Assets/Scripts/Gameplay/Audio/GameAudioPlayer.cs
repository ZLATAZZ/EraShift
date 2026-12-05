using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace VVK.Gameplay.Audio
{
    public sealed class GameAudioPlayer : MonoBehaviour, IGameAudioPlayer
    {
        [Header("References")]
        [SerializeField] private AudioSource _uiAudioSource;

        [Header("Mixer")]
        [SerializeField] private AudioMixerGroup _sfxMixerGroup;

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)] private float _masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _spatialBlend = 1f;

        private GameAudioConfig _config;

        [Inject]
        public void Construct(GameAudioConfig config)
        {
            _config = config;
        }

        private void Awake()
        {
            if (_uiAudioSource == null)
            {
                Debug.LogError($"{nameof(GameAudioPlayer)} is missing UI AudioSource.", this);
                enabled = false;
            }
        }

        public void Play(GameAudioId id)
        {
            if (_uiAudioSource == null)
            {
                return;
            }

            if (!TryGetClip(id, out AudioClip clip, out float volume))
            {
                return;
            }

            _uiAudioSource.PlayOneShot(clip, volume * _masterVolume);
        }

        public void PlayAt(GameAudioId id, Vector3 position)
        {
            if (!TryGetClip(id, out AudioClip clip, out float volume))
            {
                return;
            }

            GameObject audioObject = new GameObject($"OneShotAudio_{id}");
            audioObject.transform.position = position;

            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = volume * _masterVolume;
            source.spatialBlend = _spatialBlend;
            source.outputAudioMixerGroup = _sfxMixerGroup;
            source.playOnAwake = false;

            source.Play();

            Destroy(audioObject, clip.length + 0.1f);
        }

        private bool TryGetClip(GameAudioId id, out AudioClip clip, out float volume)
        {
            if (_config == null)
            {
                Debug.LogWarning($"{nameof(GameAudioConfig)} is not assigned.", this);
                clip = null;
                volume = 1f;
                return false;
            }

            return _config.TryGetClip(id, out clip, out volume);
        }
    }
}