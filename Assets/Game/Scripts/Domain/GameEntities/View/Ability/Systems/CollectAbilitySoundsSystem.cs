using Game.Components;
using Game.ECS.SystemGroups;
using Modules.AudioEvents;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game.Scripts.Domain.GameEntities.View.Ability
{
    [UpdateInGroup(typeof(AbilitiesSystemGroup), OrderLast = true)]
    public partial struct CollectAbilitySoundsSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<AbilitySoundRequest>();
            state.RequireForUpdate<ModelLink>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            Entity requestBufferEntity =
                SystemAPI.GetSingletonEntity<AbilitySoundRequest>();

            EndSimulationEntityCommandBufferSystem.Singleton endSimulationCommandBufferSystem =
                SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();

            EntityCommandBuffer commandBuffer =
                endSimulationCommandBufferSystem.CreateCommandBuffer(state.WorldUnmanaged);

            state.Dependency = new CollectAbilitySoundsJob
            {
                RequestBufferEntity = requestBufferEntity,
                CommandBuffer = commandBuffer.AsParallelWriter(),
                StartedEvents = SystemAPI.GetComponentLookup<AbilityStartedEvent>(true),
                ExecutedEvents = SystemAPI.GetComponentLookup<AbilityExecutedEvent>(true),
                AbilitySoundSettings = SystemAPI.GetComponentLookup<AbilitySounds>(true)
            }.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        private partial struct CollectAbilitySoundsJob : IJobEntity
        {
            public Entity RequestBufferEntity;
            public EntityCommandBuffer.ParallelWriter CommandBuffer;

            [ReadOnly] public ComponentLookup<AbilityStartedEvent> StartedEvents;
            [ReadOnly] public ComponentLookup<AbilityExecutedEvent> ExecutedEvents;
            [ReadOnly] public ComponentLookup<AbilitySounds> AbilitySoundSettings;
            
            private void Execute(
                [ChunkIndexInQuery]
                int chunkIndex,
                in ModelLink modelLink,
                in LocalToWorld localToWorld)
            {
                Entity actor = modelLink.Value;
                float3 position = localToWorld.Position;

                if (StartedEvents.TryGetComponent(actor, out AbilityStartedEvent startedEvent) &&
                    StartedEvents.IsComponentEnabled(actor) &&
                    AbilitySoundSettings.TryGetComponent(
                        startedEvent.Definition, out AbilitySounds startedSounds))
                    AppendSoundRequest(chunkIndex, startedSounds.Started, position);

                if (ExecutedEvents.TryGetComponent(actor, out AbilityExecutedEvent executedEvent)
                    && ExecutedEvents.IsComponentEnabled(actor)
                    && AbilitySoundSettings.TryGetComponent(
                        executedEvent.Definition, out AbilitySounds executedSounds))
                    AppendSoundRequest(chunkIndex, executedSounds.Executed, position);
            }

            private void AppendSoundRequest(
                int chunkIndex,
                AudioEventKey audioEventKey,
                float3 position)
            {
                if (audioEventKey.Equals(default(AudioEventKey)))
                    return;

                CommandBuffer.AppendToBuffer(
                    chunkIndex,
                    RequestBufferEntity,
                    new AbilitySoundRequest
                    {
                        Key = audioEventKey,
                        Position = position
                    });
            }
        }
    }
}