using Game;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class ProjectileView : MonoBehaviour
    {
        [SerializeField] private GameObject _visual;
        [SerializeField] private ParticleSpawner _impactVfx;

        private float _firstAge;
        
        public int FireTick { get; private set; }

        public void Initialize(int fireTick, float firstAge)
        {
            FireTick = fireTick;
            _firstAge = firstAge;
        }

        public void Draw(
            in ProjectileData projectile,
            ProjectileConfig config,
            float age,
            float duration)
        {
            float progress = Mathf.InverseLerp(_firstAge, duration, age);

            float elapsed = progress * duration;

            Vector3 position = projectile.PositionAt(elapsed, config.Speed, config.Range);

            SetPositionAndRotation(position, projectile.Direction);
            
            if(!_visual.activeSelf)
                _visual.SetActive(true);
        }

        public void PlayImpact(in ProjectileData projectile)
        {
            SetPositionAndRotation(projectile.EndPosition, projectile.Direction);

            Hide();
            
            _impactVfx.Play();
        }

        public void Hide()
        {
            if (_visual.activeSelf)
                _visual.SetActive(false);
        }

        private void SetPositionAndRotation(Vector3 position, Vector3 direction) => 
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction));
    }
}