using System;
using Fusion;
using Game.Money;
using Game.Player;
using Game.Scripts.App;
using Game.UI;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scopes
{
    public class GameplayScope : LifetimeScope
    {
        [Header("Player")]
        [SerializeField]
        private NetworkPrefabRef _playerPrefab;
        [SerializeField] private NetworkPrefabRef _characterPrefab;
        [SerializeField] private SpawnPointService _playerSpawnPoints;
        [SerializeField] private PlayerManager _playerManager;
        [SerializeField] private CinemachineCamera _playerCamera;

        [Space(5)]
        [Header("Money")]
        [SerializeField]
        private MoneyStorage _moneyStorage;
        [SerializeField] private MoneyStorageView _moneyStorageView;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            ConfigurePlayer(builder);
            ConfigureMoney(builder);
            
            ConfigureNetworkObjectProvider(builder);
        }

        private void ConfigurePlayer(IContainerBuilder builder)
        {
            builder.Register<PlayerCharacterSpawner>(Lifetime.Scoped)
                .WithParameter(_characterPrefab)
                .WithParameter(_playerSpawnPoints);

            builder.RegisterComponent(_playerManager)
                .WithParameter(_playerPrefab);

            builder.Register<PlayerFactory>(Lifetime.Scoped);
            
            builder.RegisterInstance(_playerCamera);
        }

        private void ConfigureMoney(IContainerBuilder builder)
        {
            builder.RegisterInstance(_moneyStorage);
            builder.RegisterInstance(_moneyStorageView);
            builder.RegisterEntryPoint<MoneyStoragePresenter>();
        }

        private void ConfigureNetworkObjectProvider(IContainerBuilder builder)
        {
            GameNetworkObjectProvider provider = null;

            builder.RegisterBuildCallback(resolver =>
            {
                NetworkRunner runner = NetworkRunner.GetRunnerForGameObject(gameObject);

                if (runner == null)
                    throw new InvalidOperationException("NetworkRunner not found.");

                if (runner.ObjectProvider is not GameNetworkObjectProvider objectProvider)
                    throw new InvalidOperationException("GameNetworkObjectProvider not found.");

                provider = objectProvider;
                
                resolver.Inject(provider);
            });

            builder.RegisterDisposeCallback(resolver =>
            {
                if (provider != null)
                    provider.ClearPlayerFactory(resolver.Resolve<PlayerFactory>());
            });
        }
    }
}