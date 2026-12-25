using System;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class Enemy : 
        MonoBehaviour,
        MovementComponent.ICondition
    {
        private HealthComponent _health;
        private MovementComponent _movement;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _movement = GetComponent<MovementComponent>();

            _movement.SetCondition(this);
        }

        bool MovementComponent.ICondition.IsMet()
        {
            return _health.IsAlive;
        }
    }
}