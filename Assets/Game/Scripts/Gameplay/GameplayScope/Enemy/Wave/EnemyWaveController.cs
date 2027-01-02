using Fusion;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public class EnemyWaveController : NetworkBehaviour
    {
        private Transform _target;

        private MatchConfig _config;
        private EnemySpawner _spawner;
        private EnemyLifecycle _lifecycle;
        
        public bool IsCompleted => Status == WaveStatus.Completed;
        
        [Networked]
        public WaveStatus Status { get; private set; }
        
        [Networked]
        public int RemainingToSpawn { get; private set; }
        
        [Networked]
        private TickTimer SpawnTimer { get; set; }
        
        [Inject]
        public void Construct(
            Transform target,
            MatchConfig config,
            EnemySpawner spawner,
            EnemyLifecycle lifecycle)
        {
            _target = target;
            _config = config;
            _lifecycle = lifecycle;
            _spawner = spawner;
        }

        public override void Spawned()
        {
            base.Spawned();

            if (HasStateAuthority)
                _lifecycle.Eliminated += OnEnemyEliminated;
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
            
            if (_lifecycle != null)
                _lifecycle.Eliminated -= OnEnemyEliminated;
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            if (!HasStateAuthority || 
                Status != WaveStatus.Running ||
                RemainingToSpawn == 0 ||
                !SpawnTimer.Expired(Runner))
                return;

            SpawnTimer = default;

            NetworkObject enemy = _spawner.Spawn(_target);
            _lifecycle.Register(enemy);

            RemainingToSpawn--;

            if (RemainingToSpawn > 0)
                SpawnTimer = TickTimer.CreateFromSeconds(Runner, _config.SpawnInterval);
        }

        public void StartWave()
        {
            if (!HasStateAuthority || Status != WaveStatus.NotStarted)
                return;

            RemainingToSpawn = _config.EnemyCount;

            SpawnTimer = TickTimer.CreateFromSeconds(Runner, _config.SpawnInterval);

            Status = WaveStatus.Running;
        }

        public void CancelWave()
        {
            if (!StateBufferIsValid || !HasStateAuthority || Status != WaveStatus.Running)
                return;

            SpawnTimer = default;

            Status = WaveStatus.Cancelled;
        }
        
        private void OnEnemyEliminated(NetworkObject enemy, EnemyEliminationReason reason)
        {
            if (Status != WaveStatus.Running)
                return;

            if (RemainingToSpawn == 0 && _lifecycle.ActiveCount == 0)
                Status = WaveStatus.Completed;
        }
    }
}