using Game.Fsm;
using Gameplay.States;

namespace Gameplay
{
    public class MatchStateMachine : StateMachine<MatchState>
    {
        public MatchStateMachine(RunningState running, CanStartMatchCondition canStart)
        {
            AddState(MatchState.WaitingForPlayers);
            AddState(MatchState.Running, running);
            AddState(MatchState.Lost);
            AddState(MatchState.Won);
            
            AddTransition(MatchState.WaitingForPlayers, MatchState.Running, canStart);
        }
    }
}