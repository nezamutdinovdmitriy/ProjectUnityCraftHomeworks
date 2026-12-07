using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public sealed class GameStateAuthoring : MonoBehaviour
    {
        private sealed class Baker : Baker<GameStateAuthoring>
        {
            public override void Bake(GameStateAuthoring authoring)
            {
                AddComponent(GetEntity(TransformUsageFlags.None), new GameState
                {
                    Value = GameStateType.Playing
                });
            }
        }
    }
}