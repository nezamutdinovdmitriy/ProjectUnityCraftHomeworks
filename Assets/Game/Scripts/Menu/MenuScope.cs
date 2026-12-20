using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Menu
{
    public class MenuScope : LifetimeScope
    {
        [SerializeField] private MenuView _menuView;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            builder.RegisterInstance(_menuView);
            builder.RegisterEntryPoint<MenuPresenter>();
        }
    }
}   