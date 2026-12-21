using Fusion;
using Sirenix.OdinInspector;
using UnityEngine;
using VContainer;

namespace Gameplay.Enemy
{
    public class EnemyWaveController : NetworkBehaviour
    {
        [SerializeField] private Transform _target;
        
        private EnemySpawner _enemySpawner;

        [Inject]
        public void Construct(EnemySpawner spawner)
        {
            _enemySpawner = spawner;
        }

        [Button]
        public void SpawnEnemy()
        {
            if (!HasStateAuthority)
                return;

            _enemySpawner.Spawn(_target);
        }
    }
}