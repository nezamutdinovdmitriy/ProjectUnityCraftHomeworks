using Game.Components;
using Game.ECS.SystemGroups;
using Game.UseCases;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game.Scripts.Domain.GameEntities.Content.Units.Archer
{
    [UpdateInGroup(typeof(AbilitiesSystemGroup))]
    public partial struct ArcherShotSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<ArcherShot>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            EntityCommandBuffer.ParallelWriter commands = SystemAPI
                .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged)
                .AsParallelWriter();

            state.Dependency = new ArcherShotJob
            {
                Commands = commands,
                Healths = SystemAPI.GetComponentLookup<Health>(true),
                WorldTransforms = SystemAPI.GetComponentLookup<LocalToWorld>(true),
                PrefabTransforms = SystemAPI.GetComponentLookup<LocalTransform>(true),
                Damages = SystemAPI.GetComponentLookup<Damage>(true)
            }.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(Components.Archer), typeof(AIControlled))]
        [WithPresent(
            typeof(AbilityWindup),
            typeof(AbilityCooldown),
            typeof(AbilityStartedEvent),
            typeof(AbilityExecutedEvent))]
        private partial struct ArcherShotJob : IJobEntity
        {
            public EntityCommandBuffer.ParallelWriter Commands;

            [ReadOnly] public ComponentLookup<Health> Healths;
            [ReadOnly] public ComponentLookup<LocalToWorld> WorldTransforms;
            [ReadOnly] public ComponentLookup<LocalTransform> PrefabTransforms;
            [ReadOnly] public ComponentLookup<Damage> Damages;
            
            private void Execute(
                [ChunkIndexInQuery] int chunkIndex,
                Entity archer,
                in Health health,
                in LocalToWorld transform,
                in TargetEntity detectedTarget,
                in StoppingDistance stoppingDistance,
                in FirePoint firePoint,
                ref ArcherShot shot,
                ref Ammo ammo,
                ref AbilityWindup windup,
                EnabledRefRW<AbilityWindup> windupEnabled,
                ref AbilityCooldown cooldown,
                EnabledRefRW<AbilityCooldown> cooldownEnabled,
                ref AbilityStartedEvent startedEvent,
                EnabledRefRW<AbilityStartedEvent> startedEventEnabled,
                ref AbilityExecutedEvent executedEvent,
                EnabledRefRW<AbilityExecutedEvent> executedEventEnabled)
            {
                if (health.IsDead())
                {
                    shot.PendingTarget = Entity.Null;
                    windup.Time = 0f;
                    windupEnabled.ValueRW = false;
                    return;
                }

                if (shot.PendingTarget == Entity.Null)
                {
                    Entity target = detectedTarget.Value;
                    float range = stoppingDistance.Value;

                    if (cooldownEnabled.ValueRO ||
                        ammo.Value < shot.AmmoCost ||
                        target == Entity.Null ||
                        !Healths.TryGetComponent(target, out Health targetHealth) ||
                        targetHealth.IsDead() ||
                        !WorldTransforms.TryGetComponent(target, out LocalToWorld targetTransform) ||
                        math.distancesq(transform.Position, targetTransform.Position) > range * range ||
                        !WorldTransforms.HasComponent(firePoint.Value) ||
                        !PrefabTransforms.HasComponent(shot.ProjectilePrefab))
                        return;

                    shot.PendingTarget = target;
                    windup.Time = math.max(0f, shot.WindupDuration);
                    windupEnabled.ValueRW = windup.Time > 0f;

                    startedEvent.Definition = archer;
                    startedEventEnabled.ValueRW = true;
                }

                if (windupEnabled.ValueRO)
                    return;

                Entity shotTarget = shot.PendingTarget;
                shot.PendingTarget = Entity.Null;
                windup.Time = 0f;

                if (ammo.Value < shot.AmmoCost ||
                    !Healths.TryGetComponent(shotTarget, out Health shotTargetHealth) ||
                    shotTargetHealth.IsDead() ||
                    !WorldTransforms.TryGetComponent(firePoint.Value, out LocalToWorld muzzle) ||
                    !WorldTransforms.TryGetComponent(shotTarget, out LocalToWorld aim) ||
                    !PrefabTransforms.TryGetComponent(
                        shot.ProjectilePrefab, out LocalTransform prefabTransform))
                    return;

                Entity projectile = ProjectileUseCase.Create(
                    ref Commands,
                    chunkIndex,
                    shot.ProjectilePrefab,
                    shotTarget,
                    in muzzle,
                    in aim,
                    in prefabTransform);

                if (Damages.TryGetComponent(shot.ProjectilePrefab, out Damage projectileDamage))
                {
                    Commands.SetComponent(chunkIndex, projectile, new Damage
                    {
                        Value = DamageUseCase.Calculate(projectileDamage.Value, archer, ref Damages)
                    });
                }

                ammo.Value -= shot.AmmoCost;

                cooldown.Time = math.max(0f, shot.CooldownDuration);
                cooldownEnabled.ValueRW = cooldown.Time > 0f;

                executedEvent.Definition = archer;
                executedEvent.Target = shotTarget;
                executedEventEnabled.ValueRW = true;
            }
        }
    }
}