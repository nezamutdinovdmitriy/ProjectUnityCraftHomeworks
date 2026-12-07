using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public sealed class GameDeltaTimeAuthoring : MonoBehaviour
    {
        private sealed class Baker : Baker<GameDeltaTimeAuthoring>
        {
            public override void Bake(GameDeltaTimeAuthoring authoring)
            {
                AddComponent(GetEntity(TransformUsageFlags.None), new GameDeltaTime());
            }
        }
    }
}