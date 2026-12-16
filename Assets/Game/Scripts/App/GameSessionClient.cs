using Fusion;
using Game;
using UnityEngine;

namespace App.GameSession
{
    [DisallowMultipleComponent]
    public sealed partial class GameSessionClient : MonoBehaviour, INetworkRunnerCallbacks
    {
        [SerializeField] private NetworkRunner _runnerPrefab;
        [SerializeField] private NetworkObject _playerPrefab;

        private NetworkRunner _runner;

        public async void StartSession()
        {
            _runner = CreateNetworkRunner();

            await _runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.AutoHostOrClient,
                PlayerCount = 2,
                Scene = SceneRef.FromIndex(1)
            });
        }

        private NetworkRunner CreateNetworkRunner()
        {
            _runner = Instantiate(_runnerPrefab);
            _runner.ProvideInput = true;
            _runner.AddCallbacks(this);

            return _runner;
        }

        void INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            if (!runner.IsServer)
                return;

            NetworkObject playerObject = runner.Spawn(
                _playerPrefab,
                Vector3.zero,
                Quaternion.identity,
                player,
                onBeforeSpawned: (_, obj) =>
                {
                    obj.GetComponentInChildren<HealthComponent>().Initialize();
                });
            
            runner.SetPlayerObject(player, playerObject);
        }

        void INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            if (!runner.IsServer)
                return;

            NetworkObject playerObject = runner.GetPlayerObject(player);
            runner.Despawn(playerObject);
        }
    }
}