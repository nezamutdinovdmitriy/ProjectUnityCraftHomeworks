using Game.Configs;
using Game.View.Components;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Game.Components.Authoring
{
    [DisallowMultipleComponent]
    public sealed class TeamCatalogAuthoring : MonoBehaviour
    {
        [SerializeField] private TeamCatalog _teamCatalog;
        
        private sealed class Baker : Baker<TeamCatalogAuthoring>
        {
            public override void Bake(TeamCatalogAuthoring authoring)
            {
                TeamCatalog catalog = authoring._teamCatalog;
                DependsOn(catalog);
                
                Color red = catalog.GetTeam(TeamType.Red).Color.linear;
                Color blue = catalog.GetTeam(TeamType.Blue).Color.linear;
                
                AddComponent(GetEntity(TransformUsageFlags.None), new TeamColors
                {
                    Blue = new float4(blue.r, blue.g, blue.b, blue.a),
                    Red = new float4(red.r, red.g, red.b, red.a)
                });
            }
        }
    }
}