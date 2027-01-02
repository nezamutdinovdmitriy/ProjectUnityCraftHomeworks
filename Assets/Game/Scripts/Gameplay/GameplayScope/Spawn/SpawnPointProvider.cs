using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Gameplay
{
    public sealed class SpawnPointProvider : MonoBehaviour
    {
        [SerializeField] private Transform[] _spawnPoints;

        public int Count => _spawnPoints.Length;

        private void Awake()
        {
            if (_spawnPoints == null | _spawnPoints is {Length: 0})
                throw new InvalidOperationException($"{name}: spawn points are not configured.");
            
            for (int i = 0; i < _spawnPoints.Length; i++)
                if (!_spawnPoints[i])
                    throw new InvalidOperationException($"{name}: spawn point at index {i} is missing.");
        }

        public Transform GetSpawnPoint(int index) => _spawnPoints[index];

        public Transform GetRandomSpawnPoint() => _spawnPoints[Random.Range(0, Count)];
    }
}