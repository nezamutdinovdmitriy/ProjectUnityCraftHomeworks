using Fusion;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace App
{
    [DisallowMultipleComponent]
    public sealed class AppScope : LifetimeScope
    {
        [SerializeField] private NetworkRunner _runnerPrefab;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            builder
                .Register<GameSessionClient>(Lifetime.Singleton)
                .WithParameter(_runnerPrefab);
        }
    }
}