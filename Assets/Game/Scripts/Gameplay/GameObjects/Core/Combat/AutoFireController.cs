using System;
using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(HitscanWeapon))]
    public sealed class AutoFireController : NetworkBehaviour
    {
        private const float AimTolerance = 2f;
        
        [SerializeField, Min(0f)] private float _targetingRadius;
        [SerializeField] private LayerMask _targetMask;
        [SerializeField] private float _stationaryDelay  = 0.2f;
        
        private Collider[] _targetBuffer = new Collider[16];
        private HitscanWeapon _weapon;

        [Networked] private TickTimer StationaryDelayTimer { get; set; }
        
        public override void Spawned()
        {
            base.Spawned();

            _weapon = GetComponent<HitscanWeapon>();
        }

        public void ProcessTick(MovementComponent movement)
        {
            if (movement.IsMoving)
            {
                StationaryDelayTimer = default;
                _weapon.CancelFire();
                return;
            }

            if (!StationaryDelayTimer.IsRunning)
                StationaryDelayTimer = TickTimer.CreateFromSeconds(Runner, _stationaryDelay);

            if (!StationaryDelayTimer.Expired(Runner))
                return;
            
            if (!_weapon.IsPreparingShot)
            {
                if (_weapon.IsOnCooldown)
                    return;
                
                Vector3 origin = _weapon.FireOrigin;
                float range = Mathf.Min(_targetingRadius, _weapon.Range);

                if (range <= 0f || !TryFindNearestTarget(origin, range, out Vector3 aimPoint))
                    return;

                _weapon.StartFire(aimPoint);
            }
            
            Vector3 aimDirection = _weapon.AimPoint - movement.transform.position;
            aimDirection.y = 0f;

            movement.RotateTowards(aimDirection, Runner.DeltaTime);
            
            if (Vector3.Angle(movement.transform.forward, aimDirection) <= AimTolerance)
                _weapon.TryFire();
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

        private bool TryFindNearestTarget(Vector3 origin, float range, out Vector3 aimPoint)
        {
            PhysicsScene physicsScene = Runner.GetPhysicsScene();
            int count;

            while (true)
            {
                count = physicsScene.OverlapSphere(
                    origin, range, _targetBuffer, _targetMask, QueryTriggerInteraction.Ignore);

                if (count < _targetBuffer.Length)
                    break;

                Array.Resize(ref _targetBuffer, _targetBuffer.Length * 2);
            }

            aimPoint = default;
            float nearestDistance = range * range;
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                Collider candidate = _targetBuffer[i];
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