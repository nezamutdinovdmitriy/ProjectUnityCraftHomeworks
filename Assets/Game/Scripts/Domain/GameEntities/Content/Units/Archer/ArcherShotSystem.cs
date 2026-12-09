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
                    AbilityUseCase.ResetWindup(ref windup, windupEnabled);
                    return;
                }

                if (shot.PendingTarget == Entity.Null)
                {
                    Entity target = detectedTarget.Value;

                    if (cooldownEnabled.ValueRO ||
                        ammo.Value < shot.AmmoCost ||
                        !CanStartShot(
                            target,
                            transform.Position,
                            stoppingDistance.Value,
                            firePoint.Value,
                            shot.ProjectilePrefab))
                        return;

                    shot.PendingTarget = target;
                    AbilityUseCase.StartWindup(ref windup, windupEnabled, shot.WindupDuration);
                    AbilityUseCase.NotifyStarted(archer, ref startedEvent, startedEventEnabled);
                }

                if (windupEnabled.ValueRO)
                    return;

                Entity shotTarget = shot.PendingTarget;
                shot.PendingTarget = Entity.Null;
                windup.Time = 0f;

                if (ammo.Value < shot.AmmoCost ||
                    !TryQueueShot(
                        chunkIndex, 
                        archer,
                        shotTarget,
                        firePoint.Value,
                        shot.ProjectilePrefab))
                    return;

                ammo.Value -= shot.AmmoCost;

                AbilityUseCase.StartCooldown(ref cooldown, cooldownEnabled, shot.CooldownDuration);
                AbilityUseCase.NotifyExecuted(
                    shotTarget,
                    archer,
                    ref executedEvent,
                    executedEventEnabled);
            }
            
            private bool CanStartShot(
                Entity target,
                float3 archerPosition,
                float range,
                Entity firePoint,
                Entity projectilePrefab)
            {
                float rangeSq = range * range;
                
                return target != Entity.Null &&
                       Healths.TryGetComponent(target, out Health targetHealth) &&
                       !targetHealth.IsDead() &&
                       WorldTransforms.TryGetComponent(target, out LocalToWorld targetTransform) &&
                       math.distancesq(archerPosition, targetTransform.Position) <= rangeSq &&
                       WorldTransforms.HasComponent(firePoint) &&
                       PrefabTransforms.HasComponent(projectilePrefab);
            }
            
            private bool TryQueueShot(
                int chunkIndex,
                Entity archer,
                Entity target,
                Entity firePoint,
                Entity projectilePrefab)
            {
                if (!Healths.TryGetComponent(target, out Health targetHealth) ||
                    targetHealth.IsDead() ||
                    !WorldTransforms.TryGetComponent(firePoint, out LocalToWorld muzzle) ||
                    !WorldTransforms.TryGetComponent(target, out LocalToWorld aim) ||
                    !PrefabTransforms.TryGetComponent(projectilePrefab, out LocalTransform prefabTransform))
                    return false;

                Entity projectile = ProjectileUseCase.Create(
                    ref Commands,
                    chunkIndex,
                    projectilePrefab,
                    target,
                    in muzzle,
                    in aim,
                    in prefabTransform);

                if (Damages.TryGetComponent(projectilePrefab, out Damage projectileDamage))
                {
                    Commands.SetComponent(chunkIndex, projectile, new Damage
                    {
                        Value = DamageUseCase.Calculate(projectileDamage.Value, archer, ref Damages)
                    });
                }

                return true;
            }
        }
    }
}