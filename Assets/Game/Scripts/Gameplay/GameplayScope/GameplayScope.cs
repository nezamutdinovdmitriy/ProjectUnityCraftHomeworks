using System;
using Fusion;
using Game.UI;
using Gameplay.Enemy;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Gameplay
{
    public sealed class GameplayScope : LifetimeScope
    {
        [Header("Player")]
        [SerializeField]
        private NetworkPrefabRef _playerPrefab;
        [SerializeField] private NetworkPrefabRef _characterPrefab;
        [SerializeField] private SpawnPointProvider _playerSpawnPoints;
        [SerializeField] private PlayerManager _playerManager;
        [SerializeField] private CinemachineCamera _playerCamera;

        [Space(5), Header("Enemy")]
        [SerializeField]
        private EnemyConfig _enemyConfig;
        [SerializeField] private EnemyWaveController _enemyWaveController;
        [SerializeField] private SpawnPointProvider _enemySpawnPoints;
        
        [Space(5)]
        [Header("Wallet")]
        [SerializeField]
        private SharedWallet _sharedWallet;
        [SerializeField] private TextView _textView;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            ConfigureNetwork(builder);
            ConfigurePlayers(builder);
            ConfigureEnemies(builder);
            ConfigureSharedWallet(builder);
        }

        private void ConfigureNetwork(IContainerBuilder builder)
        {
            NetworkRunner runner = NetworkRunner.GetRunnerForGameObject(gameObject);
            if(runner == null)
                throw new InvalidOperationException("NetworkRunner not found.");

            builder.RegisterInstance(runner);
            builder.RegisterEntryPoint<NetworkObjectScopeInitializer>();
        }

        private void ConfigureEnemies(IContainerBuilder builder)
        {
            builder.Register<EnemySpawner>(Lifetime.Singleton)
                .WithParameter(_enemyConfig)
                .WithParameter(_enemySpawnPoints);

            builder.RegisterComponent(_enemyWaveController);
        }
        
        private void ConfigurePlayers(IContainerBuilder builder)
        {
            builder.Register<PlayerCharacterSpawner>(Lifetime.Singleton)
                .WithParameter(_characterPrefab)
                .WithParameter(_playerSpawnPoints);
            
            builder.RegisterComponent(_playerManager)
                .WithParameter(_playerPrefab);
            
            builder.RegisterInstance(_playerCamera);
        }

        private void ConfigureSharedWallet(IContainerBuilder builder)
        {
            builder.RegisterInstance(_sharedWallet);
            builder.RegisterInstance(_textView);
            builder.RegisterEntryPoint<SharedWalletPresenter>();
        }
    }
}