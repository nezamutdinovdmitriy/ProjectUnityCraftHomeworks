using Game.Components;
using Unity.Entities;

namespace Game.UseCases
{
    public static class HealUseCase
    {
        public static bool CanHeal(
            Entity target, 
            ref ComponentLookup<Health> healthLookup,
            ref ComponentLookup<MaxHealth> maxHealthLookup,
            ref BufferLookup<HealRequest> healRequestsLookup)
        {
            return healthLookup.TryGetComponent(target, out Health health)
                   && maxHealthLookup.TryGetComponent(target, out MaxHealth maxHealth)
                   && health.IsWounded(maxHealth)
                   && healRequestsLookup.HasBuffer(target);
        }
    }
}