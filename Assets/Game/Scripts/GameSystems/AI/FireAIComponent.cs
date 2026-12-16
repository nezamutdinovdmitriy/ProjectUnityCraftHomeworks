using System;
using Fusion;
using UnityEngine;

namespace Game
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FireComponent))]
    public sealed class FireAIComponent : NetworkBehaviour
    {
        [SerializeField, Min(0f)] private float _radius;
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private float _stationaryDelay  = 0.2f;
        
        private Collider[] _buffer = new Collider[16];
        private FireComponent _fireComponent;

        [Networked] private TickTimer StationaryDelayTimer { get; set; }
        
        public override void Spawned()
        {
            base.Spawned();

            _fireComponent = GetComponent<FireComponent>();
        }

        public void ProcessTick(MovementComponent movement)
        {
            if (movement.IsMoving)
            {
                StationaryDelayTimer = default;
                _fireComponent.CancelPendingFire();
                return;
            }

            if (!StationaryDelayTimer.IsRunning)
                StationaryDelayTimer = TickTimer.CreateFromSeconds(Runner, _stationaryDelay);

            if (!StationaryDelayTimer.Expired(Runner))
                return;
            
            if (!_fireComponent.IsFireStarted)
            {
                if (_fireComponent.IsOnCooldown)
                    return;
                
                Vector3 origin = _fireComponent.FireOrigin;
                float range = Mathf.Min(_radius, _fireComponent.FireDistance);

                if (range <= 0f || !TryFindNearest(origin, range, out Vector3 aimPoint))
                    return;

                _fireComponent.Fire(aimPoint);
            }
            
            Vector3 aimDirection = _fireComponent.FireAimPoint - movement.transform.position;
            aimDirection.y = 0f;

            movement.RotationProcess(aimDirection, Runner.DeltaTime);

            const float aimTolerance = 2f;
            if (Vector3.Angle(movement.transform.forward, aimDirection) <= aimTolerance)
                _fireComponent.TryFinishFire();
        }
        
        // public override void FixedUpdateNetwork()
        // {
        //     base.FixedUpdateNetwork();
        //     
        //     if (_fireComponent.IsFireStarted || _fireComponent.IsOnCooldown)
        //         return;
        //     
        //     Vector3 origin = _fireComponent.FireOrigin;
        //     float range = Mathf.Min(_radius, _fireComponent.FireDistance);
        //
        //     if (range > 0f && TryFindNearest(origin, range, out Vector3 aimPoint))
        //         _fireComponent.Fire(aimPoint);
        // }

        private bool TryFindNearest(Vector3 origin, float range, out Vector3 aimPoint)
        {
            PhysicsScene physicsScene = Runner.GetPhysicsScene();
            int count;

            while (true)
            {
                count = physicsScene.OverlapSphere(
                    origin, range, _buffer, _layerMask, QueryTriggerInteraction.Ignore);

                if (count < _buffer.Length)
                    break;

                Array.Resize(ref _buffer, _buffer.Length * 2);
            }

            aimPoint = default;
            float nearestDistance = range * range;
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                Collider candidate = _buffer[i];
                var health = candidate.GetComponentInParent<HealthComponent>();

                if (health == null || !health.StateBufferIsValid ||
                    health.Object == Object || !health.IsAlive)
                    continue;

                Vector3 candidatePoint = candidate.bounds.center;
                float distance = (candidatePoint - origin).sqrMagnitude;

                if (distance <= 0.0001f || distance > nearestDistance ||
                    (found && Mathf.Approximately(distance, nearestDistance)))
                    continue;

                aimPoint = candidatePoint;
                nearestDistance = distance;
                found = true;
            }

            return found;
        }
    }
}