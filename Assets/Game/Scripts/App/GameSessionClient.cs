using Fusion;
using Game.Scripts.App;
using UnityEngine;

namespace App.GameSession
{
    [DisallowMultipleComponent]
    public sealed class GameSessionClient : MonoBehaviour
    {
        [SerializeField] private NetworkRunner _runnerPrefab;

        private NetworkRunner _runner;

        public async void StartSession()
        {
            _runner = CreateNetworkRunner();

            await _runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.AutoHostOrClient,
                PlayerCount = 2,
                Scene = SceneRef.FromIndex(1),
                ObjectProvider = _runner.GetComponent<GameNetworkObjectProvider>()
            });
        }

        private NetworkRunner CreateNetworkRunner()
        {
            _runner = Instantiate(_runnerPrefab);
            _runner.ProvideInput = true;

            return _runner;
        }
    }
}