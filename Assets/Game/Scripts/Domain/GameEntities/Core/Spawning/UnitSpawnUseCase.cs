using Game.Components;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Game.UseCases
{
    public static class UnitSpawnUseCase
    {
        public static LocalTransform GetTransform(
            in LocalToWorld point,
            in LocalTransform prefabTransform)
        {
            LocalTransform transform = prefabTransform;

            transform.Position = point.Position;
            transform.Rotation = math.mul(point.Rotation, prefabTransform.Rotation);

            return transform;
        }

        public static void Create(
            ref EntityCommandBuffer commands,
            Entity prefab,
            in LocalTransform transform,
            TeamType team)
        {
            Entity unit = commands.Instantiate(prefab);
            commands.SetComponent(unit, transform);
            commands.SetComponent(unit, new Team { Value = team });
        }
        
        public static bool HasValidSpawnPoints(
            EntityManager entityManager,
            DynamicBuffer<UnitSpawnPoint> points)
        {
            for (int i = 0; i < points.Length; i++)
                if (!entityManager.HasComponent<LocalToWorld>(points[i].Value))
                    return false;

            return true;
        }
    }
}