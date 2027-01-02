using System;
using Fusion;
using Game.UI;
using Gameplay.States;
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
        private MatchConfig _matchConfig;

        [SerializeField] private MatchCycle _matchCycle;
        [SerializeField] private MatchController _matchController;

        [Space(5)]
        [Header("Portal")]
        [SerializeField]
        private HealthComponent _portalHealth;

        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            NetworkRunner runner = NetworkRunner.GetRunnerForGameObject(gameObject);

            if (!runner)
                throw new InvalidOperationException("NetworkRunner not found.");

            ConfigureNetwork(builder, runner);
            ConfigurePlayers(builder);
            ConfigureSharedWallet(builder);
            
            if (!runner.IsServer)
                return;

            ConfigureEnemies(builder, runner);
            ConfigurePortal(builder);
            ConfigureMatch(builder, runner);
        }

        private static void RegisterGlobal<T>(
            IContainerBuilder builder,
            NetworkRunner runner,
            T component)
            where T : SimulationBehaviour
        {
            builder.RegisterComponent(component);

            builder.RegisterBuildCallback(_ => 
                runner.AddGlobal(component));

            builder.RegisterDisposeCallback(_ =>
            {
                if (runner &&
                    runner.IsRunning &&
                    !runner.IsShutdown &&
                    component &&
                    component.Runner == runner)
                    runner.RemoveGlobal(component);
            });
        }

        private void ConfigurePortal(IContainerBuilder builder)
        {
            if(!_portalHealth)
                throw new InvalidOperationException("Portal health is not assigned.");
            
            builder.RegisterEntryPoint<PortalDamageController>()
                .WithParameter(_portalHealth);
        }
        
        private void ConfigureNetwork(IContainerBuilder builder, NetworkRunner runner)
        {
            builder.RegisterInstance(runner);

            builder.RegisterEntryPoint<NetworkObjectScopeInitializer>();

            builder.RegisterInstance(_matchCycle);
        }
        
        private void ConfigureSharedWallet(IContainerBuilder builder)
        {
            builder.RegisterInstance(_sharedWallet);
            builder.RegisterInstance(_textView);
            builder.RegisterEntryPoint<SharedWalletPresenter>();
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
        
        private void ConfigureEnemies(IContainerBuilder builder, NetworkRunner runner)
        {
            builder.RegisterInstance(_enemyConfig);

            builder.Register<EnemySpawner>(Lifetime.Singleton)
                .WithParameter(_enemySpawnPoints);

            builder.Register<EnemyDeathCondition>(Lifetime.Singleton)
                .As<IEnemyEliminationCondition>();

            builder.Register<EnemyReachedPortalCondition>(Lifetime.Singleton)
                .As<IEnemyEliminationCondition>();

            RegisterGlobal(builder, runner, _enemyLifecycle);

            builder.RegisterComponent(_enemyWaveController)
                .WithParameter(_portalHealth.transform);
        }

        private void ConfigureMatch(IContainerBuilder builder, NetworkRunner runner)
        {
            builder.RegisterInstance(_matchConfig);

            builder.Register<CanStartMatchCondition>(Lifetime.Singleton);

            builder.Register<RunningState>(Lifetime.Singleton);

            builder.Register<MatchStateMachine>(Lifetime.Singleton);

            RegisterGlobal(builder, runner, _matchController);
        }
    }
}