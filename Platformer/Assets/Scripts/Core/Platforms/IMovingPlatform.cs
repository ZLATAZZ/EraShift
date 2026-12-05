using UnityEngine;

namespace VVK.Core.Platforms
{
    public interface IMovingPlatform
    {
        Vector3 DeltaPosition { get; }
        Vector3 Velocity { get; }
        Transform Transform { get; }
    }
}