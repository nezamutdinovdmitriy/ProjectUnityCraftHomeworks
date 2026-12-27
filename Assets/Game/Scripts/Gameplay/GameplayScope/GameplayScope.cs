using System;
using Fusion;
using Game.UI;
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
        [SerializeField] private EnemyLifecycle _enemyLifecycle;

        [Space(5)]
        [Header("Wallet")]
        [SerializeField]
        private SharedWallet _sharedWallet;
        [SerializeField] private TextView _textView;

        [Space(5)]
        [Header("Match")]
        [SerializeField]
        private MatchController _matchController;
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            NetworkRunner runner = ConfigureNetwork(builder);

            ConfigurePlayers(builder);

            ConfigureEnemies(builder, runner);

            ConfigureSharedWallet(builder);

            ConfigureMatch(builder);
        }

        private NetworkRunner ConfigureNetwork(IContainerBuilder builder)
        {
            NetworkRunner runner = NetworkRunner.GetRunnerForGameObject(gameObject);
            if (runner == null)
                throw new InvalidOperationException("NetworkRunner not found.");

            builder.RegisterInstance(runner);
            builder.RegisterEntryPoint<NetworkObjectScopeInitializer>();

            return runner;
        }

        private void ConfigureMatch(IContainerBuilder builder)
        {
            builder.RegisterComponent(_matchController);
        }
        
        private void ConfigureEnemies(IContainerBuilder builder, NetworkRunner runner)
        {
            builder.RegisterInstance(_enemyConfig);
            
            builder.Register<EnemySpawner>(Lifetime.Singleton)
                .WithParameter(_enemySpawnPoints);

            builder.Register<EnemyDeathCondition>(Lifetime.Singleton)
                .As<IEnemyEliminationCondition>();

            builder.Register<EnemyReachedPortalCondition>(Lifetime.Singleton)
                .As<IEnemyEliminationCondition>();

            ConfigureEnemyLifecycle(builder, runner);

            builder.RegisterComponent(_enemyWaveController);
        }

        private void ConfigureEnemyLifecycle(IContainerBuilder builder, NetworkRunner runner)
        {
            builder.RegisterComponent(_enemyLifecycle);

            if (!runner.IsServer)
                return;

            builder.RegisterBuildCallback(resolver =>
            {
                EnemyLifecycle lifecycle = resolver.Resolve<EnemyLifecycle>();

                runner.AddGlobal(lifecycle);
            });

            builder.RegisterDisposeCallback(_ =>
            {
                if (runner &&
                    runner.IsRunning &&
                    !runner.IsShutdown&&
                    _enemyLifecycle &&
                    _enemyLifecycle.Runner == runner)
                {
                    runner.RemoveGlobal(_enemyLifecycle);
                }
            });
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