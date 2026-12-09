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
                    AbilityUseCase.ResetWindup(ref windup, windupEnabled);
                    return;
                }

                if (heal.PendingTarget == Entity.Null)
                {
                    Entity target = detectedTarget.Value;

                    if (cooldownEnabled.ValueRO ||
                        mana.Value < heal.ManaCost ||
                        heal.HealAmount <= 0f ||
                        !CanStartHeal(target, transform.Position, stoppingDistance.Value))
                        return;

                    heal.PendingTarget = target;
                    AbilityUseCase.StartWindup(ref windup, windupEnabled, heal.WindupDuration);
                    AbilityUseCase.NotifyStarted(mage, ref startedEvent, startedEventEnabled);
                }

                if (windupEnabled.ValueRO)
                    return;

                Entity healTarget = heal.PendingTarget;
                heal.PendingTarget = Entity.Null;
                windup.Time = 0f;

                if (mana.Value < heal.ManaCost ||
                    !TryQueueHeal(chunkIndex, healTarget, heal.HealAmount))
                    return;

                mana.Value -= heal.ManaCost;

                AbilityUseCase.StartCooldown(ref cooldown, cooldownEnabled, heal.CooldownDuration);
                AbilityUseCase.NotifyExecuted(
                    healTarget,
                    mage,
                    ref executedEvent,
                    executedEventEnabled);
            }
            
            private bool CanStartHeal(Entity target, float3 magePosition, float range)
            {
                float rangeSq = range * range;
                
                return target != Entity.Null &&
                       HealUseCase.CanHeal(target, ref Healths, ref MaxHealths, ref HealRequests) &&
                       WorldTransforms.TryGetComponent(target, out LocalToWorld targetTransform) &&
                       math.distancesq(magePosition, targetTransform.Position) <= rangeSq;
            }

            private bool TryQueueHeal(int chunkIndex, Entity target, float amount)
            {
                if (!HealUseCase.CanHeal(target, ref Healths, ref MaxHealths, ref HealRequests))
                    return false;

                Commands.AppendToBuffer(chunkIndex, target, new HealRequest
                {
                    Value = amount
                });

                return true;
            }
        }
    }
}