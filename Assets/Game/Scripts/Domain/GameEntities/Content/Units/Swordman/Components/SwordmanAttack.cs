using Unity.Entities;

namespace Game.Components
{
    public struct SwordmanAttack : IComponentData
    {
        public float WindupDuration;
        public float CooldownDuration;
        public float BaseDamage;

        public Entity PendingTarget;
    }
}