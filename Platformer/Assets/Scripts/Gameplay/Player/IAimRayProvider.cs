using UnityEngine;

namespace VVK.Gameplay.Player
{
    public interface IAimRayProvider
    {
        Ray GetAimRay();
    }
}