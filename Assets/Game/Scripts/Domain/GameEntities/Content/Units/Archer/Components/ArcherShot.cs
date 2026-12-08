using Unity.Entities;

namespace Game.Components
{
    public struct ArcherShot : IComponentData
    {
        public Entity ProjectilePrefab;
        public Entity PendingTarget;
        public float WindupDuration;
        public float CooldownDuration;
        public int AmmoCost;
    }
}