using System;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    public sealed class EnemyLifecycle : SimulationBehaviour, IAfterTick, ISpawned, IDespawned
    {
        [Serializable]
        private struct EliminationRule
        {
            public EnemyEliminationReason Reason;

            [Min(0)] public int DespawnDelayTicks;
        }

        public event Action<NetworkObject, EnemyEliminationReason> Eliminated;

        [SerializeField] private EliminationRule[] _rules = Array.Empty<EliminationRule>();

        private EnemySpawner _spawner;
        private IReadOnlyList<IEnemyEliminationCondition> _conditions;

        private readonly Dictionary<EnemyEliminationReason, int> _priorities = new();

        private readonly HashSet<NetworkObject> _activeEnemies = new();

        private readonly SortedList<uint, (NetworkObject Enemy, EnemyEliminationReason Reason)>
            _pendingEliminations = new();

        private readonly List<(NetworkId Id, TickTimer Timer)> _pendingDespawns = new();

        public int ActiveCount => _activeEnemies.Count;

        [Inject]
        public void Construct(
            EnemySpawner spawner,
            IReadOnlyList<IEnemyEliminationCondition> conditions)
        {
            _spawner = spawner;
            _conditions = conditions;

            _priorities.Clear();
            InitializePriorities();
        }

        void ISpawned.Spawned()
        {
            if (!Runner || Runner.IsShutdown)
                return;

            foreach (IEnemyEliminationCondition condition in _conditions)
                condition.Satisfied += OnConditionSatisfied;
        }

        void IDespawned.Despawned(NetworkRunner runner, bool hasState)
        {
            foreach (var condition in _conditions)
                condition.Satisfied -= OnConditionSatisfied;

            try
            {
                bool canDespawn =
                    runner &&
                    runner.IsRunning &&
                    !runner.IsShutdown;

                foreach (NetworkObject enemy in _activeEnemies)
                {
                    if (!enemy || !enemy.IsValid)
                        continue;

                    Unsubscribe(enemy);

                    if (canDespawn)
                        _spawner.Despawn(enemy);
                }

                if (!canDespawn)
                    return;

                foreach (var pending in _pendingDespawns)
                {
                    if (runner.TryFindObject(
                            pending.Id,
                            out NetworkObject enemy))
                    {
                        _spawner.Despawn(enemy);
                    }
                }
            }
            finally
            {
                _activeEnemies.Clear();
                _pendingEliminations.Clear();
                _pendingDespawns.Clear();
            }
        }

        public void AfterTick()
        {
            ProcessPendingEliminations();
            ProcessPendingDespawns();
        }

        public void Register(NetworkObject enemy)
        {
            if (!_activeEnemies.Add(enemy))
                return;

            foreach (var condition in _conditions)
                condition.Subscribe(enemy);
        }

        private void Unsubscribe(NetworkObject enemy)
        {
            foreach (var condition in _conditions)
                condition.Unsubscribe(enemy);
        }

        private void ProcessPendingEliminations()
        {
            while (_pendingEliminations.Count > 0)
            {
                (NetworkObject Enemy, EnemyEliminationReason Reason) pending = _pendingEliminations.Values[0];

                _pendingEliminations.RemoveAt(0);

                Eliminate(pending.Enemy, pending.Reason);
            }
        }

        private void ProcessPendingDespawns()
        {
            for (int i = _pendingDespawns.Count - 1; i >= 0; i--)
            {
                (NetworkId Id, TickTimer Timer) pending = _pendingDespawns[i];

                if (!pending.Timer.Expired(Runner))
                    continue;

                _pendingDespawns.RemoveAt(i);

                if (Runner.TryFindObject(pending.Id, out NetworkObject enemy))
                    _spawner.Despawn(enemy);
            }
        }

        private void Eliminate(NetworkObject enemy, EnemyEliminationReason reason)
        {
            if (!_activeEnemies.Remove(enemy))
                return;

            Unsubscribe(enemy);

            EliminationRule rule = _rules[_priorities[reason]];
            int delayTicks = rule.DespawnDelayTicks;

            NetworkId id = enemy.Id;

            try
            {
                Eliminated?.Invoke(enemy, reason);
            }
            finally
            {
                if (delayTicks > 0)
                    _pendingDespawns.Add((id, TickTimer.CreateFromTicks(Runner, delayTicks)));
                else
                    _spawner.Despawn(enemy);
            }
        }

        private void OnConditionSatisfied(
            NetworkObject enemy,
            EnemyEliminationReason reason)
        {
            if (!_activeEnemies.Contains(enemy))
                return;

            uint id = enemy.Id.Raw;

            if (_pendingEliminations.TryGetValue(
                    id, out var pending) &&
                _priorities[pending.Reason] <= _priorities[reason])
                return;

            _pendingEliminations[id] = (enemy, reason);
        }

        private void InitializePriorities()
        {
            for (int i = 0; i < _rules.Length; i++)
            {
                EliminationRule rule = _rules[i];

                if (!_priorities.TryAdd(rule.Reason, i))
                    throw new InvalidOperationException($"Duplicate elimination reason: {rule.Reason}");
            }

            foreach (IEnemyEliminationCondition condition in _conditions)
                if (!_priorities.ContainsKey(condition.Reason))
                    throw new InvalidOperationException($"Missing elimination rule: {condition.Reason}");
        }
    }
}