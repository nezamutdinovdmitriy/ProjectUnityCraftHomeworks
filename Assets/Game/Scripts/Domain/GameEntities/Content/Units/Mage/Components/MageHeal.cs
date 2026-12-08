using Unity.Entities;

namespace Game.Components
{
    public struct MageHeal : IComponentData
    {
        public Entity PendingTarget;
        public float WindupDuration;
        public float CooldownDuration;
        public float HealAmount;
        public float ManaCost;
    }
}