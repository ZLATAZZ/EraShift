using UnityEngine;

namespace VVK.Core.Platforms
{
    public sealed class MovingPlatform : MonoBehaviour, IMovingPlatform
    {
        private const int InvalidTweenId = -1;

        [Header("Points")]
        [SerializeField] private Transform _startPoint;
        [SerializeField] private Transform _endPoint;

        [Header("Movement")]
        [SerializeField, Min(0.01f)] private float _duration = 2f;
        [SerializeField] private LeanTweenType _easeType = LeanTweenType.easeInOutSine;
        [SerializeField] private bool _useLocalPosition;
        [SerializeField] private bool _playOnStart = true;
        [SerializeField] private bool _loop = true;

        private int _tweenId = InvalidTweenId;
        private Vector3 _previousPosition;
        private Vector3 _deltaPosition;
        private Vector3 _velocity;

        public Vector3 DeltaPosition => _deltaPosition;
        public Vector3 Velocity => _velocity;
        public Transform Transform => transform;

        private void Awake()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            SetPlatformPosition(_startPoint);
            ResetMotionState();
        }

        private void Start()
        {
            if (_playOnStart)
            {
                StartMovement();
            }
        }

        private void LateUpdate()
        {
            _deltaPosition = transform.position - _previousPosition;
            _velocity = Time.deltaTime > 0f
                ? _deltaPosition / Time.deltaTime
                : Vector3.zero;

            _previousPosition = transform.position;
        }

        private void OnDisable()
        {
            CancelTween();
            _deltaPosition = Vector3.zero;
            _velocity = Vector3.zero;
        }

        public void StartMovement()
        {
            if (!enabled)
            {
                return;
            }

            CancelTween();

            SetPlatformPosition(_startPoint);
            ResetMotionState();

            LTDescr tween = MoveTo(_endPoint)
                .setEase(_easeType);

            if (_loop)
            {
                tween.setLoopPingPong();
            }

            _tweenId = tween.id;
        }

        public void StopMovement()
        {
            CancelTween();
            _deltaPosition = Vector3.zero;
            _velocity = Vector3.zero;
        }

        private LTDescr MoveTo(Transform targetPoint)
        {
            return _useLocalPosition
                ? LeanTween.moveLocal(gameObject, targetPoint.localPosition, _duration)
                : LeanTween.move(gameObject, targetPoint.position, _duration);
        }

        private void SetPlatformPosition(Transform point)
        {
            if (_useLocalPosition)
            {
                transform.localPosition = point.localPosition;
                return;
            }

            transform.position = point.position;
        }

        private void ResetMotionState()
        {
            _previousPosition = transform.position;
            _deltaPosition = Vector3.zero;
            _velocity = Vector3.zero;
        }

        private void CancelTween()
        {
            if (_tweenId == InvalidTweenId)
            {
                return;
            }

            LeanTween.cancel(_tweenId);
            _tweenId = InvalidTweenId;
        }

        private bool ValidateConfiguration()
        {
            if (_startPoint == null || _endPoint == null)
            {
                Debug.LogError($"{nameof(MovingPlatform)} requires start and end points.", this);
                return false;
            }

            return true;
        }
    }
}