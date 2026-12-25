using Game;
using UnityEngine;

namespace Gameplay
{
    public class HealthView : MonoBehaviour
    {
        private static readonly int IsDead = Animator.StringToHash(nameof(IsDead));

        [SerializeField] private GameObject _visual;
        
        [SerializeField] private HealthComponent _health;
        
        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSpawner _deathVfx;

        private void OnEnable() => _health.HealthChanged += OnHealthChanged;
        private void OnDisable() => _health.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(float previous, float current)
        {
            if (previous > 0 && current <= 0)
            {
                _visual.SetActive(false);
                _deathVfx.Play();
            }
            else if(previous <= 0 && current > 0)
            {
                _visual.SetActive(true);
            }

            // _animator.SetBool(IsDead, current);
            //
            // if (current <= 0 || previous <= 0)
            //     return;
            //
            // if(current < previous)
            //     _animator.SetTrigger(Hit);
            // else if(current > previous)
            //     _animator.SetTrigger(Heal);
        }
    }
}