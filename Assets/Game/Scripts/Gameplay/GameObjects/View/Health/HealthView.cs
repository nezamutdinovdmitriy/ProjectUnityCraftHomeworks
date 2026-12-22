using UnityEngine;

namespace Gameplay
{
    public class HealthView : MonoBehaviour
    {
        private static readonly int IsDead = Animator.StringToHash(nameof(IsDead));
        private static readonly int Hit = Animator.StringToHash(nameof(Hit));
        private static readonly int Heal = Animator.StringToHash(nameof(Heal));
        
        [SerializeField] private HealthComponent _health;
        [SerializeField] private Animator _animator;

        private void OnEnable() => _health.HealthChanged += OnHealthChanged;
        private void OnDisable() => _health.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(float previous, float current)
        {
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