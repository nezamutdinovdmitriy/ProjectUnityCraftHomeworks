using System;
using Cysharp.Threading.Tasks;
using Fusion;
using UnityEngine;
using Object = UnityEngine.Object;

namespace App
{
    public sealed class GameSessionClient
    { 
        private readonly NetworkRunner _runnerPrefab;
        private NetworkRunner _runner;

        public GameSessionClient(NetworkRunner runnerPrefab)
        {
            _runnerPrefab = runnerPrefab;
        }
        
        public async UniTask<StartGameResult> StartGameAsync()
        {
            if (!await ShutdownAsync(ShutdownReason.Ok))
                return null;

            try
            {
                _runner = CreateRunner();

                return await _runner.StartGame(new StartGameArgs
                {
                    GameMode = GameMode.AutoHostOrClient,
                    PlayerCount = 2,
                    Scene = SceneRef.FromIndex(1)
                });
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return null;
            }
        }

        public async UniTask<bool> ShutdownAsync(ShutdownReason reason)
        {
            if (!_runner)
                return true;

            try
            {
                await _runner.Shutdown(destroyGameObject: true, shutdownReason: reason);
                _runner = null;

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return false;
            }
        }
        
        private NetworkRunner CreateRunner()
        {
            NetworkRunner runner = Object.Instantiate(_runnerPrefab);
            runner.ProvideInput = true;

            return runner;
        }
    }
}