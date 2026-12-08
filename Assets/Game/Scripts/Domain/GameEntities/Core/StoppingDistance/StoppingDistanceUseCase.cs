using Game.Components;
using Unity.Entities;

namespace Game.UseCases
{
    public static class StoppingDistanceUseCase
    {
        public static bool TryGetStoppingDistance(
            Entity actor,
            ref ComponentLookup<StoppingDistance> stoppingDistances,
            ref ComponentLookup<SelectedAbility> selectedAbilities,
            ref ComponentLookup<AbilityDefinition> abilityDefinitions,
            out float distance)
        {
            if (stoppingDistances.TryGetComponent(actor, out StoppingDistance stoppingDistance))
            {
                distance = stoppingDistance.Value;
                return true;
            }

            if (selectedAbilities.TryGetComponent(actor, out SelectedAbility selectedAbility)
                && abilityDefinitions.TryGetComponent(
                    selectedAbility.Value, out AbilityDefinition definition))
            {
                distance = definition.Range;
                return true;
            }

            distance = 0f;
            return false;
        }
    }
}