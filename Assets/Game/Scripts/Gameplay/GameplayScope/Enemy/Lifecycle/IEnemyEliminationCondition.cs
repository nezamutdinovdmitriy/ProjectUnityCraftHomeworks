using System;
using Fusion;

namespace Gameplay
{
    public interface IEnemyEliminationCondition
    {
        event Action<NetworkObject, EnemyEliminationReason> Satisfied;
        
        EnemyEliminationReason Reason { get; }
        
        void Subscribe(NetworkObject enemy);
        void Unsubscribe(NetworkObject enemy);
    }
}