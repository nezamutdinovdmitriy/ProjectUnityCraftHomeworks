using System;
using System.Collections.Generic;

namespace Game.Fsm
{
    public abstract class StateMachine<TKey>
    {
        private sealed class Node
        {
            public readonly TKey Id;
            public readonly IState Behaviour;

            public readonly List<StateTransition<TKey>> Transitions = new();

            public Node(TKey id, IState behaviour)
            {
                Id = id;
                Behaviour = behaviour;
            }
        }

        public event Action<TKey, TKey> StateChanged;
        
        private readonly Dictionary<TKey, Node> _nodes = new();

        private Node _current;

        public bool IsRunning => _current != null;

        public TKey Current => IsRunning ? _current.Id : throw new InvalidOperationException("FSM is not running.");

        protected void AddState(TKey id, IState behaviour = null)
        {
            _nodes.Add(id, new Node(id, behaviour));
        }


        protected void AddTransition(TKey from, TKey to, ICondition condition)
        {
            if (!_nodes.ContainsKey(to))
                throw new ArgumentException($"Unknown state: {to}", nameof(to));
            
            _nodes[from].Transitions.Add(new StateTransition<TKey>(to, condition));
        }

        public void Start(TKey initial)
        {
            if(IsRunning)
                throw new InvalidOperationException("FSM is already running.");

            Enter(_nodes[initial]);
        }

        public void Tick()
        {
            if(!IsRunning)
                return;

            foreach (StateTransition<TKey> transition in _current.Transitions)  
            {
                if(!transition.CanTransition())
                    continue;

                TKey previous = _current.Id;
                Node next = _nodes[transition.To];

                Stop();
                Enter(next);

                StateChanged?.Invoke(previous, next.Id);

                return;
            }
        }

        public void Stop()
        {
            Node previous = _current;

            _current = null;
            
            previous?.Behaviour?.Exit();
        }

        private void Enter(Node node)
        {
            node.Behaviour?.Enter();

            _current = node;
        }
    }
}