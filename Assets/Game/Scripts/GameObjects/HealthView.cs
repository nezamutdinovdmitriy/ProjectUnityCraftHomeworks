using UnityEngine;

namespace Game
{
    public class HealthView : MonoBehaviour
    {
        [SerializeField] private HealthComponent _health;
        //[SerializeField] private Animator _animator;
        
        private void OnEnable()
        {
            _health.DamageTaken += OnDamageTaken;
        }

        private void OnDisable()
        {
            _health.DamageTaken -= OnDamageTaken;
        }

        private void OnDamageTaken()
        {
            Debug.Log("[HealthView] OnDamageTaken invoked!");
        }
    }
}