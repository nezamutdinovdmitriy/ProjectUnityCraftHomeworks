using Fusion;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class MatchController : SimulationBehaviour, IDespawned
    {
        private MatchCycle _cycle;
        private MatchStateMachine _machine;

        private bool _started;

        [Inject]
        public void Construct(MatchCycle cycle, MatchStateMachine machine)
        {
            _cycle = cycle;
            _machine = machine;
        }

        void IDespawned.Despawned(NetworkRunner runner, bool hasState)
        {
            _machine.StateChanged -= OnStateChange;
            
            _started = false;
            
            _machine.Stop();
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            if (!_cycle.StateBufferIsValid || !_cycle.HasStateAuthority)
                return;

            if (!_started)
            {
                _started = true;
                
                _machine.Start(_cycle.State);
                _machine.StateChanged += OnStateChange;
            }

            _machine.Tick();
        }

        private void OnStateChange(MatchState previous, MatchState current) => 
            _cycle.SetState(current);
    }
}