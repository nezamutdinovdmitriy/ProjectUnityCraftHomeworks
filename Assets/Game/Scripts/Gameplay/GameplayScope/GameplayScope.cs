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
        [SerializeField] private SpawnPointProvider _spawnPointProvider;
        [SerializeField] private PlayerManager _playerManager;
        [SerializeField] private CinemachineCamera _playerCamera;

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
            ConfigureSharedWallet(builder);
        }

        private void ConfigureNetwork(IContainerBuilder builder)
        {
            NetworkRunner runner = NetworkRunner.GetRunnerForGameObject(gameObject);
            if(runner == null)
                throw new InvalidOperationException("NetworkRunner not found.");

            builder.RegisterInstance(runner);
            builder.RegisterEntryPoint<NetworkObjectScopeInitializer>(Lifetime.Scoped);
        }
        
        private void ConfigurePlayers(IContainerBuilder builder)
        {
            builder.Register<PlayerCharacterSpawner>(Lifetime.Scoped)
                .WithParameter(_characterPrefab)
                .WithParameter(_spawnPointProvider);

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