using Game.Components;
using Game.ECS.SystemGroups;
using Game.UseCases;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game.Systems
{
    [UpdateInGroup(typeof(AbilitiesSystemGroup))]
    public partial struct SwordmanAttackSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<SwordmanAttack>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            EntityCommandBuffer.ParallelWriter commands = SystemAPI
                .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged)
                .AsParallelWriter();

            state.Dependency = new AttackJob
            {
                Commands = commands,
                Healths = SystemAPI.GetComponentLookup<Health>(true),
                Transforms = SystemAPI.GetComponentLookup<LocalToWorld>(true),
                Damages = SystemAPI.GetComponentLookup<Damage>(true),
                DamageRequests = SystemAPI.GetBufferLookup<TakeDamageRequest>(true)
            }.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(Swordman), typeof(AIControlled))]
        [WithPresent(
            typeof(AbilityWindup),
            typeof(AbilityCooldown),
            typeof(AbilityStartedEvent),
            typeof(AbilityExecutedEvent))]
        private partial struct AttackJob : IJobEntity
        {
            public EntityCommandBuffer.ParallelWriter Commands;

            [ReadOnly] public ComponentLookup<Health> Healths;
            [ReadOnly] public ComponentLookup<LocalToWorld> Transforms;
            [ReadOnly] public ComponentLookup<Damage> Damages;
            [ReadOnly] public BufferLookup<TakeDamageRequest> DamageRequests;

            private void Execute(
                [ChunkIndexInQuery]
                int chunkIndex,
                Entity swordman,
                in Health health,
                in LocalToWorld transform,
                in TargetEntity detectedTarget,
                in StoppingDistance stoppingDistance,
                ref SwordmanAttack attack,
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
                    attack.PendingTarget = Entity.Null;
                    AbilityUseCase.ResetWindup(ref windup, windupEnabled);
                    return;
                }

                if (attack.PendingTarget == Entity.Null)
                {
                    Entity target = detectedTarget.Value;

                    if (cooldownEnabled.ValueRO ||
                        !CanStartAttack(target, transform.Position, stoppingDistance.Value))
                        return;

                    attack.PendingTarget = target;
                    AbilityUseCase.StartWindup(ref windup, windupEnabled, attack.WindupDuration);
                    AbilityUseCase.NotifyStarted(swordman, ref startedEvent, startedEventEnabled);
                }

                if (windupEnabled.ValueRO)
                    return;

                Entity attackTarget = attack.PendingTarget;
                attack.PendingTarget = Entity.Null;
                windup.Time = 0f;

                if (!TryQueueDamage(chunkIndex, swordman, attackTarget, attack.BaseDamage))
                    return;

                AbilityUseCase.StartCooldown(ref cooldown, cooldownEnabled, attack.CooldownDuration);
                AbilityUseCase.NotifyExecuted(
                    attackTarget, swordman, ref executedEvent, executedEventEnabled);
            }
            
            private bool CanStartAttack(Entity target, float3 swordmanPosition, float range)
            {
                float rangeSq = range * range;
                
                return target != Entity.Null &&
                       Healths.TryGetComponent(target, out Health targetHealth) &&
                       !targetHealth.IsDead() &&
                       Transforms.TryGetComponent(target, out LocalToWorld targetTransform) &&
                       math.distancesq(swordmanPosition, targetTransform.Position) <= rangeSq;
            }

            private bool TryQueueDamage(int chunkIndex, Entity swordman, Entity target, float baseDamage)
            {
                if (!Healths.TryGetComponent(target, out Health targetHealth) ||
                    targetHealth.IsDead() ||
                    !DamageRequests.HasBuffer(target))
                    return false;

                Commands.AppendToBuffer(chunkIndex, target, new TakeDamageRequest
                {
                    Damage = DamageUseCase.Calculate(baseDamage, swordman, ref Damages)
                });

                return true;
            }
        }
    }
}