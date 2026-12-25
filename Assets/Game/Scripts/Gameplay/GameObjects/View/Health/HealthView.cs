using Game;
using UnityEngine;

namespace Gameplay
{
    public class HealthView : MonoBehaviour
    {
        private static readonly int IsDead = Animator.StringToHash(nameof(IsDead));

        [Header("Settings")]
        [SerializeField] private GameObject _visual;
        [SerializeField] private Animator _animator;
        [SerializeField] private HealthComponent _health;
        
        [Space(5), Header("VFXs")]
        [SerializeField] private ParticleSpawner _deathVfx;
        [SerializeField] private ParticleSpawner _damageVfx;

        private void OnEnable() => _health.HealthChanged += OnHealthChanged;
        private void OnDisable() => _health.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(float previous, float current)
        {
            if (previous > 0 && current <= 0)
            {
                _visual.SetActive(false);
                _deathVfx.Play();
                return;
            }

            if (previous <= 0 && current > 0)
            {
                _visual.SetActive(true);
                return;
            }
            
            if(current < previous)
                _damageVfx.Play();
        }
    }
}