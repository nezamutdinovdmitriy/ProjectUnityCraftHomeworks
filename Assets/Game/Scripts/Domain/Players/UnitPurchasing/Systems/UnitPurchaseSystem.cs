using Game.Components;
using Game.ECS.SystemGroups;
using Game.UseCases;
using SampleGame;
using Unity.Entities;

namespace Game.Systems
{
    [UpdateInGroup(typeof(GenerateRequestsSystemGroup))]
    public partial class UnitPurchaseSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<UnitCatalogReference>();
            RequireForUpdate<UnitPrefab>();
            RequireForUpdate<UnitPurchaseRequest>();
            RequireForUpdate<UnitSpawnRequest>();
        }

        protected override void OnUpdate()
        {
            UnitCardsCatalog catalog = SystemAPI
                .GetSingleton<UnitCatalogReference>().Catalog.Value;

            if (catalog == null)
                return;

            DynamicBuffer<UnitPrefab> unitPrefabs = SystemAPI
                .GetSingletonBuffer<UnitPrefab>(true);

            if (unitPrefabs.IsEmpty || unitPrefabs.Length != catalog.Cards.Count)
                return;

            foreach (var (
                         spawnRequests,
                         spawnPoints,
                         baseTeam,
                         baseHealth)
                     in SystemAPI.Query<
                             DynamicBuffer<UnitSpawnRequest>,
                             DynamicBuffer<UnitSpawnPoint>,
                             RefRO<Team>,
                             RefRO<Health>>()
                         .WithAll<Base, UnitSpawnRandom>())
            {
                if (baseHealth.ValueRO.IsDead() || spawnPoints.IsEmpty)
                    continue;

                if (!UnitSpawnUseCase.HasValidSpawnPoints(EntityManager, spawnPoints))
                    continue;

                ProcessPurchaseRequestsForTeam(baseTeam.ValueRO.Value, catalog, unitPrefabs, spawnRequests);
            }

            ClearUnprocessedPurchaseRequests();
        }

        private void ProcessPurchaseRequestsForTeam(
            TeamType team,
            UnitCardsCatalog catalog,
            DynamicBuffer<UnitPrefab> unitPrefabs,
            DynamicBuffer<UnitSpawnRequest> spawnRequests)
        {
            foreach (var (
                         purchaseRequests,
                         energy,
                         playerTeam)
                     in SystemAPI.Query<
                             DynamicBuffer<UnitPurchaseRequest>,
                             RefRW<Energy>,
                             RefRO<Team>>()
                         .WithAll<Player>())
            {
                if (playerTeam.ValueRO.Value != team || purchaseRequests.IsEmpty)
                    continue;

                ref Energy playerEnergy = ref energy.ValueRW;

                foreach (var request in purchaseRequests)
                {
                    UnitPurchaseUseCase.Purchase(
                        EntityManager,
                        catalog,
                        unitPrefabs,
                        request,
                        ref playerEnergy,
                        spawnRequests);
                }
            }
        }

        private void ClearUnprocessedPurchaseRequests()
        {
            foreach (DynamicBuffer<UnitPurchaseRequest> purchaseRequests
                     in SystemAPI.Query<DynamicBuffer<UnitPurchaseRequest>>()
                         .WithAll<Player, Energy, Team>())
            {
                if (!purchaseRequests.IsEmpty)
                    purchaseRequests.Clear();
            }
        }
    }
}