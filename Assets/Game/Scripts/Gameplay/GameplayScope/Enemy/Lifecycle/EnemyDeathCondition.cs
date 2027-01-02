using System;
using Fusion;

namespace Gameplay
{
    public sealed class EnemyDeathCondition : IEnemyEliminationCondition
    {
        public event Action<NetworkObject, EnemyEliminationReason> Satisfied;
        
        public EnemyEliminationReason Reason => EnemyEliminationReason.Killed;
        
        public void Subscribe(NetworkObject enemy)
        {
            HealthComponent health = enemy.GetBehaviour<HealthComponent>();
            health.Died += OnDied;
        }

        public void Unsubscribe(NetworkObject enemy)
        {
            HealthComponent health = enemy.GetBehaviour<HealthComponent>();
            health.Died -= OnDied;
        }
        
        private void OnDied(HealthComponent health) => 
            Satisfied?.Invoke(health.Object, Reason);
    }
}