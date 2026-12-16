using Game.Player;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scopes
{
    [DisallowMultipleComponent]
    public sealed class PlayerScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            
            builder.RegisterComponent(GetComponent<PlayerCharacterProvider>());
            builder.RegisterComponent(GetComponent<PlayerInputController>());
            builder.RegisterComponent(GetComponent<PlayerCameraPresenter>());
        }
    }
}