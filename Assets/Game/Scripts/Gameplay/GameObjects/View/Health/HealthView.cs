using UnityEngine;

namespace Gameplay
{
    public class HealthView : MonoBehaviour
    {
        [SerializeField] private HealthComponent _health;
        
        private void OnEnable() => _health.DamageTaken += OnDamageTaken;
        private void OnDisable() => _health.DamageTaken -= OnDamageTaken;

        private void OnDamageTaken() => Debug.Log("[HealthView] OnDamageTaken invoked!");
    }
}