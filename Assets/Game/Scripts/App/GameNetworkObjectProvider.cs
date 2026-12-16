using System;
using Fusion;
using Game.Player;
using Game.Scopes;
using UnityEngine;
using VContainer;

namespace Game.Scripts.App
{
    [DisallowMultipleComponent]
    public class GameNetworkObjectProvider : NetworkObjectProviderDefault
    {
        private PlayerFactory _playerFactory;

        [Inject]
        public void Construct(PlayerFactory playerFactory)
        {
            _playerFactory = playerFactory;
        }

        protected override NetworkObject InstantiatePrefab(
            NetworkRunner runner,
            NetworkObject prefab)
        {
            if (!prefab.TryGetComponent(out PlayerScope playerScope))
                return base.InstantiatePrefab(runner, prefab);

            if (_playerFactory == null)
                throw new InvalidOperationException("PlayerFactory has not been injected.");

            PlayerScope scope = _playerFactory.Create(playerScope);

            return scope.GetComponent<NetworkObject>();
        }

        public void ClearPlayerFactory(PlayerFactory playerFactory)
        {
            if (_playerFactory == playerFactory)
                _playerFactory = null;
        }
    }
}