using Roguelite.Prototype.Common;

namespace Roguelite.Prototype.Domain
{
    public readonly struct EnemyKilledEvent : IGameEvent
    {
    }

    public readonly struct ExpCollectedEvent : IGameEvent
    {
        public readonly int Amount;

        public ExpCollectedEvent(int amount)
        {
            Amount = amount;
        }
    }

    public readonly struct HitstopRequestedEvent : IGameEvent
    {
        public readonly float Duration;

        public HitstopRequestedEvent(float duration)
        {
            Duration = duration;
        }
    }

    public readonly struct CameraShakeRequestedEvent : IGameEvent
    {
        public readonly float Intensity;

        public CameraShakeRequestedEvent(float intensity)
        {
            Intensity = intensity;
        }
    }
}
