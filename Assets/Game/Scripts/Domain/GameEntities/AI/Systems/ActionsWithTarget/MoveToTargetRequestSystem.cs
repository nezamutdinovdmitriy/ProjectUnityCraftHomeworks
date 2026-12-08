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
    [UpdateInGroup(typeof(GenerateRequestsSystemGroup))]
    public partial struct MoveToTargetRequestSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            state.Dependency = new GenerateMoveRequestJob
            {
                Transforms = SystemAPI.GetComponentLookup<LocalTransform>(true),
                Healths = SystemAPI.GetComponentLookup<Health>(true),
            }.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        [WithAll(typeof(AIControlled))]
        [WithDisabled(typeof(MovementRequest))]
        private partial struct GenerateMoveRequestJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<LocalTransform> Transforms;
            [ReadOnly] public ComponentLookup<Health> Healths;

            private void Execute(
                in Health selfHealth,
                in LocalTransform selfTransform,
                in TargetEntity target,
                in StoppingDistance stoppingDistance,
                ref MovementRequest request,
                EnabledRefRW<MovementRequest> requestEnabled)
            {
                Entity targetEntity = target.Value;

                if (selfHealth.IsDead() || targetEntity == Entity.Null)
                    return;

                if (!Transforms.TryGetComponent(targetEntity, out LocalTransform targetTransform) ||
                    !Healths.TryGetComponent(targetEntity, out Health targetHealth) ||
                    targetHealth.IsDead())
                    return;

                float3 delta = targetTransform.Position - selfTransform.Position;
                float range = stoppingDistance.Value;

                if (math.lengthsq(delta) <= range * range)
                    return;

                request.Direction = math.normalizesafe(delta);
                requestEnabled.ValueRW = true;
            }
        }
    }
}