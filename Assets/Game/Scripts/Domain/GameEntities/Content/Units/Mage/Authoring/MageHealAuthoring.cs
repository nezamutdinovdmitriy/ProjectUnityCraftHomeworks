using Modules.AudioEvents;
using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public sealed class MageHealAuthoring : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _healRange = 15f;
        [SerializeField, Min(0f)] private float _healWindup = 0.5f;
        [SerializeField, Min(0f)] private float _healCooldown = 5f;
        [SerializeField, Min(0f)] private float _healAmount = 3f;
        [SerializeField, Min(0f)] private float _manaCost = 5f;
        
        [SerializeField] private AudioEventSerialized _startedSound;
        [SerializeField] private AudioEventSerialized _healSound;
        
        private sealed class Baker : Baker<MageHealAuthoring>
        {
            public override void Bake(MageHealAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent(entity, new MageHeal
                {
                    WindupDuration = authoring._healWindup,
                    CooldownDuration = authoring._healCooldown,
                    HealAmount = authoring._healAmount,
                    ManaCost = authoring._manaCost
                });

                AddComponent(entity, new StoppingDistance
                {
                    Value = authoring._healRange
                });

                AddComponent(entity, new AbilityWindup());
                SetComponentEnabled<AbilityWindup>(entity, false);

                AddComponent(entity, new AbilityCooldown());
                SetComponentEnabled<AbilityCooldown>(entity, false);

                AddComponent(entity, new AbilityStartedEvent());
                SetComponentEnabled<AbilityStartedEvent>(entity, false);

                AddComponent(entity, new AbilityExecutedEvent());
                SetComponentEnabled<AbilityExecutedEvent>(entity, false);

                AddComponent(entity, new AbilitySounds
                {
                    Started = string.IsNullOrEmpty(authoring._startedSound.Key)
                        ? default(AudioEventKey)
                        : authoring._startedSound,
                    Executed = string.IsNullOrEmpty(authoring._healSound.Key)
                        ? default(AudioEventKey)
                        : authoring._healSound
                });
            }
        }
    }
}