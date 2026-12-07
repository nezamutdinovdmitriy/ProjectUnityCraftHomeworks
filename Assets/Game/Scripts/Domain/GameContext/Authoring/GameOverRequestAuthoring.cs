using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public sealed class GameOverRequestAuthoring : MonoBehaviour
    {
        private sealed class Baker : Baker<GameOverRequestAuthoring>
        {
            public override void Bake(GameOverRequestAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.None);
                
                AddComponent(entity, new GameOverRequest());
                SetComponentEnabled<GameOverRequest>(entity, false);
            }
        }
    }
}