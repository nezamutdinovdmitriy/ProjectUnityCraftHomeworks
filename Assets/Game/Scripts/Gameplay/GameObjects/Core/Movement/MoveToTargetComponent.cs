using System;
using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MovementComponent))]
    public class MoveToTargetComponent : NetworkBehaviour
    {
        public event Action<MoveToTargetComponent> TargetReached;

        [SerializeField, Min(0.01f)]
        private float _reachDistance = 0.25f;

        private Transform _target;
        private MovementComponent _movementComponent;

        public override void Spawned()
        {
            base.Spawned();

            _movementComponent = GetBehaviour<MovementComponent>();
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            if (!_target)
            {
                if (_movementComponent.IsMoving)
                    _movementComponent.Stop();

                return;
            }
            
            Vector3 delta = _target.position - transform.position;
            delta.y = 0f;

            if (delta.sqrMagnitude <= _reachDistance * _reachDistance)
            {
                _target = null;
                _movementComponent.Stop();

                TargetReached?.Invoke(this);
                return;
            }

            _movementComponent.MoveStep(delta.normalized, Runner.DeltaTime);
        }

        public void SetTarget(Transform target) => _target = target;
    }
}