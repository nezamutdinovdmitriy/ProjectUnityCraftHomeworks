using System;

namespace Game.Fsm
{
    public sealed class StateTransition<TKey>
    {
        private readonly ICondition _condition;
        
        public TKey To { get; }

        public StateTransition(TKey to, ICondition condition)
        {
            _condition = condition ?? throw new ArgumentNullException(nameof(condition));
            To = to;
        }

        public bool CanTransition() => _condition.IsMet();
    }
}