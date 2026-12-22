using System;
using Fusion;

namespace Gameplay
{
    public sealed class EnemyReachedPortalCondition : IEnemyEliminationCondition
    {
        public event Action<NetworkObject, EnemyEliminationReason> Satisfied;
        
        public EnemyEliminationReason Reason => EnemyEliminationReason.ReachedPortal;

        public void Subscribe(NetworkObject enemy)
        {
            MoveToTargetComponent moveToTargetComponent = enemy.GetBehaviour<MoveToTargetComponent>();
            moveToTargetComponent.TargetReached += OnTargetReached;
        }

        public void Unsubscribe(NetworkObject enemy)
        {
            MoveToTargetComponent moveToTargetComponent = enemy.GetBehaviour<MoveToTargetComponent>();
            moveToTargetComponent.TargetReached -= OnTargetReached;
        }
        
        private void OnTargetReached(MoveToTargetComponent component) => 
            Satisfied?.Invoke(component.Object, Reason);
    }
}