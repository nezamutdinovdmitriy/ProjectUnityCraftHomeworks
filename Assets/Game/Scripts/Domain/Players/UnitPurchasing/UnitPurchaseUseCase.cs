using Game.Components;
using SampleGame;
using Unity.Entities;
using Unity.Transforms;

namespace Game.UseCases
{
    public static class UnitPurchaseUseCase
    {
        public static void Purchase(
            EntityManager entityManager,
            UnitCardsCatalog catalog,
            DynamicBuffer<UnitPrefab> unitPrefabs,
            UnitPurchaseRequest purchaseRequest,
            ref Energy energy,
            DynamicBuffer<UnitSpawnRequest> spawnRequests)
        {
            int itemIndex = purchaseRequest.ItemIndex;
            if (itemIndex < 0 || itemIndex >= unitPrefabs.Length)
                return;

            UnitCardConfig cardConfig = catalog.GetCard(itemIndex);
            if (cardConfig == null)
                return;

            int price = cardConfig.Price;
            if(price < 0 || energy.Value < price)
                return;

            Entity unitPrefab = unitPrefabs[itemIndex].Value;
            if (!entityManager.HasComponent<Prefab>(unitPrefab) ||
                !entityManager.HasComponent<Team>(unitPrefab) ||
                !entityManager.HasComponent<LocalTransform>(unitPrefab))
                return;

            spawnRequests.Add(new UnitSpawnRequest
            {
                Prefab = unitPrefab
            });

            energy.Value -= price;
        }
    }
}