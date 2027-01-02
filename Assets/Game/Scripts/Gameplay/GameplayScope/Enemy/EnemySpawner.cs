using System;
using Fusion;
using UnityEngine;

namespace Gameplay
{
    public class EnemySpawner
    {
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
            if (!target)
                throw new ArgumentNullException(nameof(target), "Enemy spawn requires a valid movement target.");
            
            Transform point = _spawnPointProvider.GetRandomSpawnPoint();

            NetworkObject enemy = _runner.Spawn(
                _config.Prefab,
                point.position,
                point.rotation,
                onBeforeSpawned: InitializeEnemy);

            enemy.GetComponent<MoveToTargetComponent>().SetTarget(target);

            return enemy;
        }

        public void Despawn(NetworkObject enemy) => 
            _runner.Despawn(enemy);

        private static void InitializeEnemy(NetworkRunner runner, NetworkObject enemy) => 
            enemy.GetComponent<HealthComponent>().Initialize();
    }
}