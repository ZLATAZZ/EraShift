using UnityEngine;

namespace VVK.Gameplay.Audio
{
    public sealed class GameMusicPlayer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private AudioSource _audioSource;

        [Header("Playlist")]
        [SerializeField] private AudioClip[] _musicClips = new AudioClip[0];
        [SerializeField] private bool _playOnStart = true;
        [SerializeField] private bool _loopPlaylist = true;
        [SerializeField] private bool _shuffle = false;

        [Header("Track Settings")]
        [SerializeField, Range(0f, 1f)] private float _trackVolume = 1f;

        private int _currentTrackIndex = -1;

        private void Awake()
        {
            ValidateReferences();
            ConfigureAudioSource();
        }

        private void Start()
        {
            if (_playOnStart)
            {
                PlayFromBeginning();
            }
        }

        private void Update()
        {
            if (_audioSource == null || _musicClips.Length == 0)
            {
                return;
            }

            if (!_audioSource.isPlaying)
            {
                PlayNextTrack();
            }
        }

        public void PlayFromBeginning()
        {
            if (_musicClips.Length == 0)
            {
                Debug.LogWarning($"{nameof(GameMusicPlayer)} has no music clips assigned.", this);
                return;
            }

            _currentTrackIndex = -1;
            PlayNextTrack();
        }

        public void Stop()
        {
            if (_audioSource != null)
            {
                _audioSource.Stop();
            }
        }

        public void PlayNextTrack()
        {
            if (_musicClips.Length == 0)
            {
                return;
            }

            int nextIndex = _shuffle
                ? GetRandomTrackIndex()
                : GetNextSequentialTrackIndex();

            AudioClip nextClip = _musicClips[nextIndex];

            if (nextClip == null)
            {
                _currentTrackIndex = nextIndex;
                PlayNextTrack();
                return;
            }

            _currentTrackIndex = nextIndex;

            _audioSource.clip = nextClip;
            _audioSource.volume = _trackVolume;
            _audioSource.loop = false;
            _audioSource.Play();
        }

        private int GetNextSequentialTrackIndex()
        {
            int nextIndex = _currentTrackIndex + 1;

            if (nextIndex >= _musicClips.Length)
            {
                return _loopPlaylist ? 0 : _currentTrackIndex;
            }

            return nextIndex;
        }

        private int GetRandomTrackIndex()
        {
            if (_musicClips.Length == 1)
            {
                return 0;
            }

            int nextIndex = _currentTrackIndex;

            while (nextIndex == _currentTrackIndex)
            {
                nextIndex = Random.Range(0, _musicClips.Length);
            }

            return nextIndex;
        }

        private void ConfigureAudioSource()
        {
            if (_audioSource == null)
            {
                return;
            }

            _audioSource.playOnAwake = false;
            _audioSource.loop = false;
            _audioSource.spatialBlend = 0f;
            _audioSource.volume = _trackVolume;
        }

        private void ValidateReferences()
        {
            if (_audioSource == null)
            {
                Debug.LogError($"{nameof(GameMusicPlayer)} is missing AudioSource.", this);
                enabled = false;
            }
        }
    }
}