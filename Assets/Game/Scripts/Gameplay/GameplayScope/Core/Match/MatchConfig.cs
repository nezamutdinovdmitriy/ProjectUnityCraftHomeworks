using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(
        fileName = "Match Config",
        menuName = "Game/New Match Config")]
    public class MatchConfig : ScriptableObject
    {
        [Header("Players")]
        [SerializeField, Min(1)]
        private int _requiredPlayers = 2;

        [Header("Wave")]
        [SerializeField, Min(1)]
        private int _enemyCount = 10;

        [SerializeField, Min(0.01f)]
        private float _spawnInterval = 2f;
        
        public int RequiredPlayers => _requiredPlayers;
        public int EnemyCount => _enemyCount;
        public float SpawnInterval => _spawnInterval;
    }
}