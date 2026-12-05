using UnityEngine;

namespace VVK.Gameplay.Player
{
    public sealed class TeleportAimView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LineRenderer _lineRenderer;
        [SerializeField] private Transform _targetMarker;
        [SerializeField] private Renderer _targetMarkerRenderer;
        [SerializeField] private Transform _lineStartOverride;

        [Header("Visual")]
        [SerializeField] private Color _validColor = Color.cyan;
        [SerializeField] private Color _invalidColor = Color.red;
        [SerializeField] private float _markerYOffset = 0.05f;

        [Header("Curve")]
        [SerializeField, Min(2)] private int _segmentCount = 24;
        [SerializeField, Min(0f)] private float _minArcHeight = 0.4f;
        [SerializeField, Min(0f)] private float _maxArcHeight = 2.25f;
        [SerializeField, Min(0f)] private float _distanceToArcHeightMultiplier = 0.18f;
        [SerializeField, Min(0f)] private float _upwardTargetHeightBonus = 0.35f;

        private MaterialPropertyBlock _propertyBlock;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
            ConfigureLineRenderer();
            Hide();
        }

        public void Show(TeleportAimResult result)
        {
            if (_lineRenderer == null || _targetMarker == null)
            {
                return;
            }

            Vector3 startPosition = _lineStartOverride != null
                ? _lineStartOverride.position
                : result.LineStartPosition;

            Vector3 endPosition = result.TargetPosition + Vector3.up * _markerYOffset;

            DrawArc(startPosition, endPosition, result.IsValid);
            ShowMarker(endPosition, result.IsValid);
        }

        public void Hide()
        {
            if (_lineRenderer != null)
            {
                _lineRenderer.gameObject.SetActive(false);
            }

            if (_targetMarker != null)
            {
                _targetMarker.gameObject.SetActive(false);
            }
        }

        private void ConfigureLineRenderer()
        {
            if (_lineRenderer == null)
            {
                Debug.LogError($"{nameof(TeleportAimView)} is missing LineRenderer.", this);
                return;
            }

            _lineRenderer.useWorldSpace = true;
            _lineRenderer.alignment = LineAlignment.View;
            _lineRenderer.textureMode = LineTextureMode.Stretch;
            _lineRenderer.positionCount = 0;
        }

        private void DrawArc(Vector3 startPosition, Vector3 endPosition, bool isValid)
        {
            _lineRenderer.gameObject.SetActive(true);

            int pointCount = Mathf.Max(2, _segmentCount);
            _lineRenderer.positionCount = pointCount;

            ApplyLineColor(isValid);

            Vector3 controlPoint = CalculateControlPoint(startPosition, endPosition);

            for (int i = 0; i < pointCount; i++)
            {
                float t = i / (float)(pointCount - 1);
                Vector3 point = EvaluateQuadraticBezier(startPosition, controlPoint, endPosition, t);
                _lineRenderer.SetPosition(i, point);
            }
        }

        private void ShowMarker(Vector3 markerPosition, bool isValid)
        {
            _targetMarker.gameObject.SetActive(true);
            _targetMarker.position = markerPosition;

            ApplyMarkerColor(isValid);
        }

        private void ApplyLineColor(bool isValid)
        {
            Color color = isValid ? _validColor : _invalidColor;
            _lineRenderer.startColor = color;
            _lineRenderer.endColor = color;
        }

        private void ApplyMarkerColor(bool isValid)
        {
            if (_targetMarkerRenderer == null)
            {
                return;
            }

            Color color = isValid ? _validColor : _invalidColor;

            _targetMarkerRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor("_BaseColor", color);
            _propertyBlock.SetColor("_Color", color);
            _targetMarkerRenderer.SetPropertyBlock(_propertyBlock);
        }

        private Vector3 CalculateControlPoint(Vector3 startPosition, Vector3 endPosition)
        {
            Vector3 midPoint = (startPosition + endPosition) * 0.5f;

            float distance = Vector3.Distance(startPosition, endPosition);
            float heightDifference = Mathf.Max(0f, endPosition.y - startPosition.y);

            float arcHeight =
                distance * _distanceToArcHeightMultiplier +
                heightDifference * _upwardTargetHeightBonus;

            arcHeight = Mathf.Clamp(arcHeight, _minArcHeight, _maxArcHeight);

            return midPoint + Vector3.up * arcHeight;
        }

        private static Vector3 EvaluateQuadraticBezier(
            Vector3 startPosition,
            Vector3 controlPoint,
            Vector3 endPosition,
            float t)
        {
            float oneMinusT = 1f - t;

            return
                oneMinusT * oneMinusT * startPosition +
                2f * oneMinusT * t * controlPoint +
                t * t * endPosition;
        }
    }
}