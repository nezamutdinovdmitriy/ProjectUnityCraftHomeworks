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
    public partial struct MageHealSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<MageHeal>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }
        
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            EntityCommandBuffer.ParallelWriter commands = SystemAPI
                .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged)
                .AsParallelWriter();

            state.Dependency = new MageHealJob
            {
                Commands = commands,
                Healths = SystemAPI.GetComponentLookup<Health>(true),
                MaxHealths = SystemAPI.GetComponentLookup<MaxHealth>(true),
                WorldTransforms = SystemAPI.GetComponentLookup<LocalToWorld>(true),
                HealRequests = SystemAPI.GetBufferLookup<HealRequest>(true)
            }.ScheduleParallel(state.Dependency);
        }
        
        [BurstCompile]
        [WithAll(typeof(Mage), typeof(AIControlled))]
        [WithPresent(
            typeof(AbilityWindup),
            typeof(AbilityCooldown),
            typeof(AbilityStartedEvent),
            typeof(AbilityExecutedEvent))]
        private partial struct MageHealJob : IJobEntity
        {
            public EntityCommandBuffer.ParallelWriter Commands;

            [ReadOnly] public ComponentLookup<Health> Healths;
            [ReadOnly] public ComponentLookup<MaxHealth> MaxHealths;
            [ReadOnly] public ComponentLookup<LocalToWorld> WorldTransforms;
            [ReadOnly] public BufferLookup<HealRequest> HealRequests;

            private void Execute(
                [ChunkIndexInQuery] int chunkIndex,
                Entity mage,
                in Health health,
                in LocalToWorld transform,
                in TargetEntity detectedTarget,
                in StoppingDistance stoppingDistance,
                ref MageHeal heal,
                ref Mana mana,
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
                    heal.PendingTarget = Entity.Null;
                    windup.Time = 0f;
                    windupEnabled.ValueRW = false;
                    return;
                }

                if (heal.PendingTarget == Entity.Null)
                {
                    Entity target = detectedTarget.Value;
                    float range = stoppingDistance.Value;

                    if (cooldownEnabled.ValueRO ||
                        mana.Value < heal.ManaCost ||
                        heal.HealAmount <= 0f ||
                        target == Entity.Null ||
                        !HealUseCase.CanHeal(target, ref Healths, ref MaxHealths, ref HealRequests) ||
                        !WorldTransforms.TryGetComponent(target, out LocalToWorld targetTransform) ||
                        math.distancesq(transform.Position, targetTransform.Position) > range * range)
                        return;

                    heal.PendingTarget = target;
                    windup.Time = math.max(0f, heal.WindupDuration);
                    windupEnabled.ValueRW = windup.Time > 0f;

                    startedEvent.Definition = mage;
                    startedEventEnabled.ValueRW = true;
                }

                if (windupEnabled.ValueRO)
                    return;

                Entity healTarget = heal.PendingTarget;
                heal.PendingTarget = Entity.Null;
                windup.Time = 0f;

                if (mana.Value < heal.ManaCost || !HealUseCase.CanHeal(
                        healTarget,
                        ref Healths,
                        ref MaxHealths,
                        ref HealRequests))
                    return;

                Commands.AppendToBuffer(chunkIndex, healTarget, new HealRequest
                {
                    Value = heal.HealAmount
                });

                mana.Value -= heal.ManaCost;

                cooldown.Time = math.max(0f, heal.CooldownDuration);
                cooldownEnabled.ValueRW = cooldown.Time > 0f;

                executedEvent.Definition = mage;
                executedEvent.Target = healTarget;
                executedEventEnabled.ValueRW = true;
            }
        }
    }
}