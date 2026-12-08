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
                    windup.Time = 0f;
                    windupEnabled.ValueRW = false;
                    return;
                }

                if (attack.PendingTarget == Entity.Null)
                {
                    Entity target = detectedTarget.Value;
                    float range = stoppingDistance.Value;

                    if (cooldownEnabled.ValueRO ||
                        target == Entity.Null ||
                        !Healths.TryGetComponent(target, out Health targetHealth) ||
                        targetHealth.IsDead() ||
                        !Transforms.TryGetComponent(target, out LocalToWorld targetTransform) ||
                        math.distancesq(transform.Position, targetTransform.Position) > range * range)
                        return;

                    attack.PendingTarget = target;
                    windup.Time = math.max(0f, attack.WindupDuration);
                    windupEnabled.ValueRW = windup.Time > 0f;

                    startedEvent.Definition = swordman;
                    startedEventEnabled.ValueRW = true;
                }

                if (windupEnabled.ValueRO)
                    return;

                Entity attackTarget = attack.PendingTarget;
                attack.PendingTarget = Entity.Null;
                windup.Time = 0f;

                if (!Healths.TryGetComponent(attackTarget, out Health attackTargetHealth) ||
                    attackTargetHealth.IsDead() ||
                    !DamageRequests.HasBuffer(attackTarget))
                    return;

                float actorDamage = Damages.TryGetComponent(swordman, out Damage damage)
                    ? damage.Value
                    : 0f;

                Commands.AppendToBuffer(chunkIndex, attackTarget, new TakeDamageRequest
                {
                    Damage = DamageUseCase.Calculate(attack.BaseDamage, actorDamage)
                });

                cooldown.Time = math.max(0f, attack.CooldownDuration);
                cooldownEnabled.ValueRW = cooldown.Time > 0f;

                executedEvent.Definition = swordman;
                executedEvent.Target = attackTarget;
                executedEventEnabled.ValueRW = true;
            }
        }
    }
}