using Fusion;
using Sirenix.OdinInspector;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    public class EnemyWaveController : NetworkBehaviour
    {
        [SerializeField] private Transform _target;
        
        private EnemySpawner _spawner;
        private EnemyLifecycle _lifecycle;
        
        [ShowInInspector, Sirenix.OdinInspector.ReadOnly]
        private int ActiveEnemies => _lifecycle?.ActiveCount ?? 0;

        [Inject]
        public void Construct(EnemySpawner spawner, EnemyLifecycle lifecycle)
        {
            _lifecycle = lifecycle;
            _spawner = spawner;
        }

        [Button]
        public void Spawn()
        {
            if (!HasStateAuthority)
                return;
            
            _lifecycle.Register(_spawner.Spawn(_target));
        }
    }
}