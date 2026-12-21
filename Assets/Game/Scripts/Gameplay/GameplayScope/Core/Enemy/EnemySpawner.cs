using Fusion;
using UnityEngine;

namespace Gameplay.Enemy
{
    public class EnemySpawner
    {
        private static readonly NetworkRunner.OnBeforeSpawned s_OnBeforeSpawned = InitializeEnemy;
        
        private readonly EnemyConfig _config;
        private readonly SpawnPointProvider _spawnPointProvider;
        private readonly NetworkRunner _runner;

        public EnemySpawner(
            EnemyConfig config,
            SpawnPointProvider spawnPointProvider,
            NetworkRunner runner)
        {
            _config = config;
            _spawnPointProvider = spawnPointProvider;
            _runner = runner;
        }

        public NetworkObject Spawn(Transform target)
        {
            Transform point = _spawnPointProvider.GetRandomSpawnPoint();

            NetworkObject enemy = _runner.Spawn(
                _config.Prefab,
                point.position,
                point.rotation,
                onBeforeSpawned: s_OnBeforeSpawned);

            enemy.GetComponent<MoveToTargetComponent>().SetTarget(target);

            return enemy;
        }

        private static void InitializeEnemy(NetworkRunner runner, NetworkObject enemy)
        {
            enemy.GetComponent<HealthComponent>().Initialize();
        }
    }
}