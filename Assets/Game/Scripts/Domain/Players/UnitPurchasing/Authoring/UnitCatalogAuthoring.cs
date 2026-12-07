using SampleGame;
using Unity.Entities;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public class UnitCatalogAuthoring : MonoBehaviour
    {
        [SerializeField] private UnitCardsCatalog _unitCardsCatalog;
        
        private sealed class Baker : Baker<UnitCatalogAuthoring>
        {
            public override void Bake(UnitCatalogAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.None);

                UnitCardsCatalog catalog = authoring._unitCardsCatalog;
                DependsOn(catalog);

                if (catalog == null || catalog.Cards.Count == 0)
                    return;

                foreach (UnitCardConfig card in catalog.Cards)
                {
                    GameObject prefab = card?.Prefab;
                    DependsOn(prefab);

                    if (prefab == null)
                        return;
                }

                AddComponent(entity, new UnitCatalogReference
                {
                    Catalog = catalog
                });

                DynamicBuffer<UnitPrefab> prefabs = AddBuffer<UnitPrefab>(entity);
                foreach (UnitCardConfig card in catalog.Cards)
                {
                    prefabs.Add(new UnitPrefab
                    {
                        Value = GetEntity(card.Prefab, TransformUsageFlags.Dynamic)
                    });
                }
            }
        }
    }
}