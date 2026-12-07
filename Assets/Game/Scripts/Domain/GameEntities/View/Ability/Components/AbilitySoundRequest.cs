using Modules.AudioEvents;
using Unity.Entities;
using Unity.Mathematics;

namespace Game.Components
{
    public struct AbilitySoundRequest : IBufferElementData
    {
        public AudioEventKey Key;
        public float3 Position;
    }
}