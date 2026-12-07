using Game.Components;
using Modules.AudioEvents;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace Game.Systems
{
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial struct AbilitySoundsSystem : ISystem
    {
        
        public void OnCreate(ref SystemState state) => 
            state.RequireForUpdate<AbilitySoundRequest>();

        public void OnUpdate(ref SystemState state)
        {
            DynamicBuffer<AbilitySoundRequest> soundRequests = SystemAPI
                .GetSingletonBuffer<AbilitySoundRequest>();
            
            if(soundRequests.IsEmpty)
                return;

            AudioSystem audioSystem = AudioSystem.Instance;

            if (audioSystem != null && audioSystem.isActiveAndEnabled)
                foreach (var request in soundRequests)
                    audioSystem.PlayEvent(request.Key, request.Position);
            
            soundRequests.Clear();
        }
    }
}