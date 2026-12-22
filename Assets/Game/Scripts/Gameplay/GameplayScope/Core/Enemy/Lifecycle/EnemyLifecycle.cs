using System;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    public sealed class EnemyLifecycle : SimulationBehaviour, IAfterTick
    {
        public event Action<NetworkObject, EnemyEliminationReason> Eliminated;

        [SerializeField]
        private EnemyEliminationReason[] _priorityOrder = Array.Empty<EnemyEliminationReason>();
        
        private EnemySpawner _spawner;
        private IReadOnlyList<IEnemyEliminationCondition> _conditions;
        
        private readonly Dictionary<EnemyEliminationReason, int> _priorities = new();
        
        private readonly HashSet<NetworkObject> _activeEnemies = new();

        private readonly SortedList<uint, (NetworkObject Enemy, EnemyEliminationReason Reason)>
            _pendingEliminations = new();

        public int ActiveCount => _activeEnemies.Count;

        [Inject]
        public void Construct(
            EnemySpawner spawner,
            IReadOnlyList<IEnemyEliminationCondition> conditions)
        {
            _spawner = spawner;
            _conditions = conditions;
        }

        public void Initialize()
        {
            InitializePriorities();
            
            foreach (var condition in _conditions)
                condition.Satisfied += OnConditionSatisfied;
        }
        
        public void Shutdown()
        {
            foreach (var condition in _conditions)
                condition.Satisfied -= OnConditionSatisfied;

            foreach (NetworkObject enemy in _activeEnemies)
            {
                if (enemy)
                    Unsubscribe(enemy);
            }

            _activeEnemies.Clear();
            _pendingEliminations.Clear();
            _priorities.Clear();
        }

        public void AfterTick()
        {
            while (_pendingEliminations.Count > 0)
            {
                (NetworkObject Enemy, EnemyEliminationReason Reason) pending = 
                    _pendingEliminations.Values[0];
                
                _pendingEliminations.RemoveAt(0);

                Eliminate(pending.Enemy, pending.Reason);
            }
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

        private void Eliminate(NetworkObject enemy, EnemyEliminationReason reason)
        {
            if (!_activeEnemies.Remove(enemy))
                return;
            
            Unsubscribe(enemy);
            
            try
            {
                Eliminated?.Invoke(enemy, reason);
            }
            finally
            {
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
            for (int i = 0; i < _priorityOrder.Length; i++)
            {
                EnemyEliminationReason reason = _priorityOrder[i];

                if (!_priorities.TryAdd(reason, i))
                    throw new InvalidOperationException($"Duplicate elimination reason: {reason}");
            }

            foreach (var condition in _conditions)
                if (!_priorities.ContainsKey(condition.Reason))
                    throw new InvalidOperationException($"Missing elimination priority: {condition.Reason}");
        }
    }
}