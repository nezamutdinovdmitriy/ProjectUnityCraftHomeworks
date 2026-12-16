using App.GameSession;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.UI
{
    public class MenuScope : LifetimeScope
    {
        [SerializeField] private MenuView _menuView;

        [SerializeField] private GameSessionClient _sessionClient;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            builder.RegisterInstance(_menuView);
            builder.RegisterInstance(_sessionClient);
            
            builder.RegisterEntryPoint<MenuPresenter>();
        }
    }
}   