using UnityEngine;

namespace VVK.Gameplay.Player
{
    public sealed class MomentumAnchorPoint : MonoBehaviour
    {
        [Header("Traversal")]
        [SerializeField] private AnchorTraversalMode _mode = AnchorTraversalMode.Vault;
        [SerializeField] private Transform _launchReference;
        [SerializeField, Min(0f)] private float _strengthMultiplier = 1f;

        public AnchorTraversalMode Mode => _mode;

        public Transform LaunchReference => _launchReference != null
            ? _launchReference
            : transform;

        public float StrengthMultiplier => _strengthMultiplier;
    }
}