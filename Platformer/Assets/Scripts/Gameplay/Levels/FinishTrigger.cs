using UnityEngine;
using Zenject;

namespace VVK.Gameplay.Levels
{
    public sealed class FinishTrigger : MonoBehaviour
    {
        private LevelFlowController _levelFlowController;
        private bool _isTriggered;

        [Inject]
        public void Construct(LevelFlowController levelFlowController)
        {
            _levelFlowController = levelFlowController;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isTriggered)
            {
                return;
            }

            if (!other.CompareTag("Player"))
            {
                return;
            }

            _isTriggered = true;
            _levelFlowController.CompleteCurrentLevelAndAdvance();
        }
    }
}