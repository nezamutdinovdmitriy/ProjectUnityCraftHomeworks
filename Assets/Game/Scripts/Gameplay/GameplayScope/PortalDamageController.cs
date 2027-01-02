using System;
using Fusion;
using VContainer.Unity;

namespace Gameplay
{
    public sealed class PortalDamageController : IInitializable, IDisposable
    {
        private readonly EnemyLifecycle _lifecycle;
        private readonly HealthComponent _health;

        public PortalDamageController(EnemyLifecycle lifecycle, HealthComponent health)
        {
            _lifecycle = lifecycle;
            _health = health;
        }

        public void Initialize()
        {
            _lifecycle.Eliminated += OnEnemyEliminated;
        }

        public void Dispose()
        {
            _lifecycle.Eliminated -= OnEnemyEliminated;
        }

        private void OnEnemyEliminated(NetworkObject enemy, EnemyEliminationReason reason)
        {
            if(reason == EnemyEliminationReason.ReachedPortal)
                _health.Reduce(1);
        }
    }
}