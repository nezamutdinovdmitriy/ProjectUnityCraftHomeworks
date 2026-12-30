using System.Collections.Generic;
using Fusion;
using Fusion.LagCompensation;
using UnityEngine;

namespace Gameplay
{
    // ReSharper disable once UnassignedGetOnlyAutoProperty
    [DisallowMultipleComponent]
    public sealed class ProjectileWorld : NetworkBehaviour, IBeforeTick
    {
        private const int BufferSize = 16;

        private static readonly PreProcessingDelegate s_filterHitboxes = FilterHitboxes;

        [SerializeField] private ProjectileConfig _config;

        [Networked, Capacity(BufferSize)]
        private NetworkArray<ProjectileData> Projectiles { get; }

        [Networked]
        private int ProjectileCount { get; set; }

        public ProjectileConfig Config => _config;

        public int Capacity => BufferSize;
        
        public bool CanLaunch => CanReuseSlot(Projectiles.GetRef(NextIndex));
        
        private int NextIndex => ProjectileCount % BufferSize;

        void IBeforeTick.BeforeTick()
        {
            int count = ProjectileCount;
            int oldestId = Mathf.Max(0, count - BufferSize);

            NetworkArray<ProjectileData> projectiles = Projectiles;

            for (int id = oldestId; id < count; id++)
            {
                ref ProjectileData projectile = ref projectiles.GetRef(id % BufferSize);

                if (projectile.State == ProjectileState.Flying)
                    Simulate(ref projectile);
            }
        }

        public ProjectileData GetProjectile(int index) => Projectiles[index];
        
        public bool TryLaunch(Vector3 origin, Vector3 direction)
        {
            int count = ProjectileCount;
            int index = count % BufferSize;

            ref ProjectileData slot = ref Projectiles.GetRef(index);

            if (!CanReuseSlot(slot))
                return false;

            Vector3 unitDirection = direction.normalized;

            if (unitDirection == Vector3.zero)
                return false;

            slot = new ProjectileData
            {
                FireTick = Runner.Tick,
                Origin = origin,
                Direction = unitDirection,
                State = ProjectileState.Flying
            };

            ProjectileCount = count + 1;

            return true;
        }

        private void Simulate(ref ProjectileData projectile)
        {
            int age = Runner.Tick.Raw - projectile.FireTick.Raw;

            if (age <= 0)
                return;

            float deltaTime = Runner.DeltaTime;
            float speed = _config.Speed;
            float range = _config.Range;

            float elapsed = age * deltaTime;
            float previousElapsed = (age - 1) * deltaTime;

            Vector3 from = projectile.PositionAt(previousElapsed, speed, range);
            Vector3 to = projectile.PositionAt(elapsed, speed, range, out bool hasReachedMaxRange);

            if (TryHit(from, to, out LagCompensatedHit hit))
            {
                Finish(ref projectile, ProjectileState.Hit, hit.Point);

                if (HasStateAuthority)
                    hit.Hitbox.Root.GetBehaviour<HealthComponent>().Reduce(_config.Damage);

                return;
            }

            if (hasReachedMaxRange)
                Finish(ref projectile, ProjectileState.Expired, to);
        }

        private bool TryHit(Vector3 from, Vector3 to, out LagCompensatedHit hit)
        {
            Vector3 segment = to - from;

            float length = segment.magnitude;

            if (length <= 0f)
            {
                hit = default;
                return false;
            }

            const HitOptions options = HitOptions.SubtickAccuracy | HitOptions.IgnoreInputAuthority;

            return Runner.LagCompensation.Raycast(
                from,
                segment / length,
                length,
                Object.InputAuthority,
                out hit,
                _config.HitMask,
                options,
                preProcessRoots: s_filterHitboxes);
        }

        private bool CanReuseSlot(in ProjectileData slot)
        {
            return slot.State switch
            {
                ProjectileState.Empty => true,

                ProjectileState.Hit or ProjectileState.Expired =>
                    Runner.Tick > slot.EndTick,

                _ => false
            };
        }

        private static void FilterHitboxes(
            Query query,
            HashSet<HitboxRoot> roots,
            HashSet<int> processedColliderIndices)
        {
            roots.RemoveWhere(static root =>
                !root ||
                !root.StateBufferIsValid ||
                !root.TryGetBehaviour(out HealthComponent health) ||
                !health.IsAlive);
        }

        private void Finish(
            ref ProjectileData projectile,
            ProjectileState state,
            Vector3 position)
        {
            projectile.EndTick = Runner.Tick;
            projectile.EndPosition = position;
            projectile.State = state;
        }
    }
}