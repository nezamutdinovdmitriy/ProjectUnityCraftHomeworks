using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class MatchCycle : NetworkBehaviour
    {
        [Networked, HideInInspector]
        public MatchState State { get; private set; } = MatchState.WaitingForPlayers;

        public void SetState(MatchState state)
        {
            if (!HasStateAuthority)
                throw new System.InvalidOperationException("State Authority required.");

            State = state;
        }
    }
}