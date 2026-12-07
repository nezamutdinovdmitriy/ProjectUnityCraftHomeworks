using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public class AbilitySoundRequestAuthoring : MonoBehaviour
    {
        private sealed class Baker : Baker<AbilitySoundRequestAuthoring>
        {
            public override void Bake(AbilitySoundRequestAuthoring authoring)
            {
                AddBuffer<AbilitySoundRequest>(GetEntity(TransformUsageFlags.None));
            }
        }
    }
}