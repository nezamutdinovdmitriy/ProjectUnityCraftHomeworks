using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(
        fileName = "Projectile Config",
        menuName = "Game/New Projectile Config")]
    public sealed class ProjectileConfig : ScriptableObject
    {
        [SerializeField, Min(0.01f)]
        private float _speed = 70f;
        
        [SerializeField, Min(0.01f)]
        private float _range = 10f; 

        [SerializeField, Min(0.01f)]
        private float _damage = 1f;

        [SerializeField]
        private LayerMask _hitMask;

        public float Speed => _speed;
        public float Range => _range;
        public float Damage => _damage;
        public LayerMask HitMask => _hitMask;

        public float Lifetime => Range / Speed;
    }
}