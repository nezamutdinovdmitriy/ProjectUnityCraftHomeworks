using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class PlayerScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            
            builder.RegisterComponent(GetComponent<PlayerCharacterProvider>());
            builder.RegisterComponent(GetComponent<PlayerCharacterController>());
            builder.RegisterEntryPoint<PlayerCameraPresenter>();
        }
    }
}