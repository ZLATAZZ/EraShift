using UnityEngine;
using UnityEngine.AI;
using VVK.Gameplay.Player;

namespace VVK.Gameplay.Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class SimpleGoblinAi : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private PlayerTriggerTarget _playerTarget;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float _patrolRadius = 8f;
        [SerializeField, Min(0f)] private float _detectionRadius = 10f;
        [SerializeField, Min(0f)] private float _attackStopDistance = 1.5f;
        [SerializeField, Min(0f)] private float _repathDelay = 0.3f;

        [Header("Patrol")]
        [SerializeField, Min(0f)] private float _patrolPointReachDistance = 0.7f;
        [SerializeField, Min(0f)] private float _idleTimeBetweenPatrols = 1f;

        private NavMeshAgent _agent;
        private Vector3 _startPosition;
        private float _nextRepathTime;
        private float _nextPatrolTime;

        private Transform PlayerTransform => _playerTarget != null
            ? _playerTarget.transform
            : null;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _startPosition = transform.position;
        }

        private void Update()
        {
            Transform playerTransform = PlayerTransform;

            if (playerTransform == null)
            {
                Patrol();
                return;
            }

            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= _detectionRadius)
            {
                ChasePlayer(playerTransform, distanceToPlayer);
                return;
            }

            Patrol();
        }

        private void ChasePlayer(Transform playerTransform, float distanceToPlayer)
        {
            if (Time.time < _nextRepathTime)
            {
                return;
            }

            _nextRepathTime = Time.time + _repathDelay;

            if (distanceToPlayer <= _attackStopDistance)
            {
                _agent.ResetPath();
                return;
            }

            _agent.SetDestination(playerTransform.position);
        }

        private void Patrol()
        {
            if (_agent.hasPath && _agent.remainingDistance > _patrolPointReachDistance)
            {
                return;
            }

            if (Time.time < _nextPatrolTime)
            {
                return;
            }

            _nextPatrolTime = Time.time + _idleTimeBetweenPatrols;

            if (TryGetRandomPoint(_startPosition, _patrolRadius, out Vector3 point))
            {
                _agent.SetDestination(point);
            }
        }

        private static bool TryGetRandomPoint(Vector3 center, float radius, out Vector3 result)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * radius;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, radius, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }

            result = center;
            return false;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Vector3 origin = Application.isPlaying ? _startPosition : transform.position;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _detectionRadius);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(origin, _patrolRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _attackStopDistance);
        }
#endif
    }
}