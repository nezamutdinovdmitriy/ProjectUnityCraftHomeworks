using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts
{
    [DisallowMultipleComponent]
    public sealed class AppScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

        }
    }
}