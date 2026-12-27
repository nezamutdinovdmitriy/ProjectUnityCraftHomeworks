using System;
using Fusion;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class HealthComponent : NetworkBehaviour
    {
        public event Action<HealthComponent> Died;
        public event Action<float, float> HealthChanged;

        private static PropertyReader<float> HealthReader =
            GetPropertyReader<float>(typeof(HealthComponent), nameof(CurrentHealth));
        
        [SerializeField] private int _maxHealth;

        [Networked, OnChangedRender(nameof(OnCurrentHealthChanged))]
        [HideInEditorMode]
        public float CurrentHealth { get; private set; }

        public bool IsAlive => CurrentHealth > 0;
        
        public void Initialize() => CurrentHealth = _maxHealth;

        [Button]
        public void Reduce(float value)
        {
            if (value <= 0 || !IsAlive)
                return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - value);
            
            Debug.Log($"Reduce | Proxy: {Object.IsProxy} | HP: {CurrentHealth}");
            
            if(!IsAlive)
                Died?.Invoke(this);
        }

        [Button]
        public void Restore(float value)
        {
            if (value <= 0)
                return;

            CurrentHealth = Mathf.Min(_maxHealth, CurrentHealth + value);
        }

        private void OnCurrentHealthChanged(NetworkBehaviourBuffer previous)
        {
            float previousHealth = HealthReader.Read(previous);

            Debug.Log(
                $"Tick: {Runner.Tick} | " +
                $"Proxy: {Object.IsProxy} | " +
                $"HP: {previousHealth} -> {CurrentHealth}");
            
            HealthChanged?.Invoke(previousHealth, CurrentHealth);
        }
    }
}