using Game.Money;
using Game.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Scopes
{
    public class GameplayScope : LifetimeScope
    {
        [SerializeField] private MoneyStorage _moneyStorage;
        [SerializeField] private MoneyStorageView _moneyStorageView;

        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            builder.RegisterInstance(_moneyStorage);
            builder.RegisterInstance(_moneyStorageView);
            builder.RegisterEntryPoint<MoneyStoragePresenter>();
        }
    }
}