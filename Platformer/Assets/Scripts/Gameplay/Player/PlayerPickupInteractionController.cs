using System.Collections;
using UnityEngine;
using VVK.Gameplay.Abilities.Pickups;
using VVK.Gameplay.Levels;
using Zenject;

namespace VVK.Gameplay.Player
{
    public sealed class PlayerPickupInteractionController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator _handAnimator;
        [SerializeField] private LevelFlowController _levelFlowController;

        [Header("Animation")]
        [SerializeField] private string _pickupTriggerName = "Pick";
        [SerializeField, Min(0f)] private float _collectDelay = 2.5f;
        [SerializeField, Min(0f)] private float _totalDuration = 4f;

        [Header("Level Flow")]
        [SerializeField] private bool _completeLevelAfterPickup = true;

        private IPlayerControlLockService _controlLockService;

        private Coroutine _routine;
        private int _pickupTriggerHash;
        private bool _controlsLocked;

        [Inject]
        public void Construct(IPlayerControlLockService controlLockService)
        {
            _controlLockService = controlLockService;
        }

        private void Awake()
        {
            _pickupTriggerHash = Animator.StringToHash(_pickupTriggerName);
        }

        public void PlayPickupSequence(AbilityPickup pickup)
        {
            if (_routine != null || pickup == null)
            {
                return;
            }

            _routine = StartCoroutine(PickupRoutine(pickup));
        }

        private IEnumerator PickupRoutine(AbilityPickup pickup)
        {
            LockControls();
            PlayPickupAnimation();

            yield return new WaitForSeconds(_collectDelay);

            pickup.Collect();

            float remainingDuration = Mathf.Max(0f, _totalDuration - _collectDelay);
            yield return new WaitForSeconds(remainingDuration);

            UnlockControls();
            _routine = null;

            if (_completeLevelAfterPickup && _levelFlowController != null)
            {
                _levelFlowController.CompleteCurrentLevelAndAdvance();
            }
        }

        private void PlayPickupAnimation()
        {
            if (_handAnimator == null)
            {
                return;
            }

            _handAnimator.ResetTrigger(_pickupTriggerHash);
            _handAnimator.SetTrigger(_pickupTriggerHash);
        }

        private void LockControls()
        {
            if (_controlsLocked)
            {
                return;
            }

            _controlLockService.Lock(this);
            _controlsLocked = true;
        }

        private void UnlockControls()
        {
            if (!_controlsLocked)
            {
                return;
            }

            _controlLockService.Unlock(this);
            _controlsLocked = false;
        }

        private void OnDisable()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }

            UnlockControls();
        }
    }
}