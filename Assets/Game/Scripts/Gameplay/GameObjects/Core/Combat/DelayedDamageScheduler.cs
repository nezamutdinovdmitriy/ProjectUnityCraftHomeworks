using System.Collections.Generic;
using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public class DelayedDamageScheduler : SimulationBehaviour, IBeforeTick
    {
        private readonly List<(NetworkId Target, Tick ImpactTick, float Damage)> _pending = new();

        public void BeforeTick()
        {
            for (int i = 0; i < _pending.Count;)
            {
                (NetworkId Target, Tick ImpactTick, float Damage) hit = _pending[i];

                if (Runner.Tick < hit.ImpactTick)
                {
                    i++;
                    continue;
                }

                _pending.RemoveAt(i);

                if (Runner.TryFindObject(hit.Target, out NetworkObject target) &&
                    target.TryGetBehaviour(out HealthComponent health) &&
                    health.IsAlive)
                {
                    health.Reduce(hit.Damage);
                }
            }
        }

        public void Schedule(NetworkId target, Tick impactTick, float damage) => 
            _pending.Add((target, impactTick, damage));
    }
}