using Fusion;
using UnityEngine;
using VContainer;

// ReSharper disable once UnassignedGetOnlyAutoProperty
namespace Game.Player
{
    [DisallowMultipleComponent]
    public class PlayerManager : NetworkBehaviour, IPlayerJoined, IPlayerLeft
    {
        [Networked, Capacity(16)]
        private NetworkDictionary<PlayerRef, NetworkObject> _players { get; }

        private NetworkPrefabRef _playerPrefab;
        private PlayerCharacterSpawner _spawner;

        [Inject]
        public void Construct(PlayerCharacterSpawner spawner, NetworkPrefabRef playerPrefab)
        {
            _playerPrefab = playerPrefab;
            _spawner = spawner;
        }

        public override void Spawned()
        {
            base.Spawned();

            if (!HasStateAuthority)
                return;

            foreach (PlayerRef player in Runner.ActivePlayers)
                Spawn(player);
        }

        public void PlayerJoined(PlayerRef player)
        {
            if (!HasStateAuthority)
                return;

            Spawn(player);
        }

        public void PlayerLeft(PlayerRef player)
        {
            if (!HasStateAuthority)
                return;

            Despawn(player);
        }

        private void Spawn(PlayerRef player)
        {
            if (_players.ContainsKey(player))
                return;

            NetworkObject playerObject = Runner.Spawn(
                _playerPrefab,
                Vector3.zero,
                Quaternion.identity,
                player);

            _players.Add(player, playerObject);
            Runner.SetPlayerObject(player, playerObject);

            _spawner.Spawn(playerObject);
        }

        private void Despawn(PlayerRef player)
        {
            if (!_players.Remove(player, out NetworkObject playerObject))
                return;

            if (!playerObject || !playerObject.IsValid)
                return;

            _spawner.Despawn(playerObject);
            Runner.Despawn(playerObject);
        }
    }
}