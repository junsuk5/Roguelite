using UnityEngine;

namespace Roguelite.Prototype.Domain
{
    public interface IPlayerInput
    {
        Vector2 Move { get; }
        bool DashPressed { get; }
        bool KeyboardFinisherPressed { get; }
        bool MouseFinisherPressed { get; }
        bool TryGetMouseAimWorldPosition(Camera camera, out Vector3 worldPos);
    }
}
