using UnityEngine;
using UnityEngine.UI;
using VVK.Gameplay.Audio;
using Zenject;

namespace VVK.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class ButtonClickSound : MonoBehaviour
    {
        [SerializeField] private GameAudioId _clickSoundId = GameAudioId.ButtonClick;

        private Button _button;
        private IGameAudioPlayer _audioPlayer;

        [Inject]
        public void Construct(IGameAudioPlayer audioPlayer)
        {
            _audioPlayer = audioPlayer;
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(PlayClickSound);
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(PlayClickSound);
            }
        }

        private void PlayClickSound()
        {
            _audioPlayer?.Play(_clickSoundId);
        }
    }
}