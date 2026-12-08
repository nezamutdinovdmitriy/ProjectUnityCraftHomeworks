using Modules.AudioEvents;
using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public sealed class ArcherShotAuthoring : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _shotRange = 20f;
        [SerializeField, Min(0f)] private float _shotWindup = 0.62f;
        [SerializeField, Min(0f)] private float _shotCooldown = 1f;
        [SerializeField, Min(0)] private int _ammoCost = 1;
        [SerializeField] private GameObject _projectilePrefab;
        
        [SerializeField] private AudioEventSerialized _startedSound;
        [SerializeField] private AudioEventSerialized _shotSound;
        
        private sealed class Baker : Baker<ArcherShotAuthoring>
        {
            public override void Bake(ArcherShotAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                Entity projectilePrefab = authoring._projectilePrefab != null
                    ? GetEntity(authoring._projectilePrefab, TransformUsageFlags.Dynamic)
                    : Entity.Null;

                AddComponent(entity, new ArcherShot
                {
                    ProjectilePrefab = projectilePrefab,
                    WindupDuration = authoring._shotWindup,
                    CooldownDuration = authoring._shotCooldown,
                    AmmoCost = authoring._ammoCost
                });

                AddComponent(entity, new StoppingDistance
                {
                    Value = authoring._shotRange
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
                    Executed = string.IsNullOrEmpty(authoring._shotSound.Key)
                        ? default(AudioEventKey)
                        : authoring._shotSound
                });
            }
        }
    }
}