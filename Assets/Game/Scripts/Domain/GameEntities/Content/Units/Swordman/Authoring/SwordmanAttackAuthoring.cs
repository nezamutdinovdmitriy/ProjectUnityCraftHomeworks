using Modules.AudioEvents;
using Unity.Entities;
using UnityEngine;

namespace Game.Components
{
    [DisallowMultipleComponent]
    public sealed class SwordmanAttackAuthoring : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float _attackRange = 2.5f;

        [SerializeField, Min(0f)]
        private float _attackWindup = 0.43f;

        [SerializeField, Min(0f)]
        private float _attackCooldown = 2f;

        [SerializeField, Min(0f)]
        private float _attackDamage = 5f;

        [SerializeField] private AudioEventSerialized _startedSound;
        [SerializeField] private AudioEventSerialized _hitSound;

        private sealed class Baker : Baker<SwordmanAttackAuthoring>
        {
            public override void Bake(SwordmanAttackAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent(entity, new SwordmanAttack
                {
                    WindupDuration = authoring._attackWindup,
                    CooldownDuration = authoring._attackCooldown,
                    BaseDamage = authoring._attackDamage
                });
                
                AddComponent(entity, new StoppingDistance
                {
                    Value = authoring._attackRange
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

                    Executed = string.IsNullOrEmpty(authoring._hitSound.Key)
                        ? default(AudioEventKey)
                        : authoring._hitSound
                });
            }
        }
    }
}