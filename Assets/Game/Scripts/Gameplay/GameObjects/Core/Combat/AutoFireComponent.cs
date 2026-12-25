using System.Collections.Generic;
using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(HitscanWeapon))]
    public sealed class AutoFireComponent : NetworkBehaviour
    {
        private const float AimTolerance = 2f;
        private const float DeadZone = 0.0001f;
        
        [SerializeField] private float _stationaryDelay = 0.2f;

        private readonly List<LagCompensatedHit> _hits = new(16);

        private HitscanWeapon _weapon;
        
        [Networked]
        private HitboxRoot Target { get; set; }
        
        [Networked]
        private TickTimer StationaryDelayTimer { get; set; }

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
                CancelPreparation();
                return;
            }

            if (!StationaryDelayTimer.IsRunning)
                StationaryDelayTimer = TickTimer.CreateFromSeconds(Runner, _stationaryDelay);

            if (!StationaryDelayTimer.Expired(Runner) || _weapon.IsOnCooldown)
                return;

            if (!_weapon.IsPreparingShot && !TryAcquireTarget())
                return;

            if (!TryTrackTarget(out Vector3 point))
            {
                CancelPreparation();
                return;
            }

            _weapon.StartFire();

            Transform body = movement.transform;

            Vector3 direction = point - body.position;
            direction.y = 0f;

            movement.RotateTowards(direction, Runner.DeltaTime);

            if (Vector3.Angle(body.forward, direction) <= AimTolerance &&
                _weapon.TryFire(point))
            {
                Target = null;
            }
        }

        private bool TryTrackTarget(out Vector3 point)
        {
            point = default;

            HitboxRoot target = Target;
            
            if (!IsValidTarget(target))
                return false;
            
            Runner.LagCompensation.PositionRotation(
                target.Hitboxes[0],
                Object.InputAuthority,
                out point,
                out _,
                subTickAccuracy: true);

            float distanceSq = (point - _weapon.FireOrigin).sqrMagnitude;

            return distanceSq > DeadZone && distanceSq <= _weapon.Range * _weapon.Range;
        }
        
        private bool TryAcquireTarget()
        {
            Vector3 origin = _weapon.FireOrigin;
            float range = _weapon.Range;

            Runner.LagCompensation.OverlapSphere(
                origin,
                range,
                Object.InputAuthority,
                _hits,
                _weapon.HitMask,
                HitOptions.SubtickAccuracy | HitOptions.IgnoreInputAuthority,
                clearHits: true);

            HitboxRoot nearestTarget = null;
            float nearestDistanceSq = range * range;

            foreach (LagCompensatedHit hit in _hits)
            {
                if(!hit.Hitbox)
                    continue;

                HitboxRoot root = hit.Hitbox.Root;
                
                if(!IsValidTarget(root) || hit.Hitbox != root.Hitboxes[0])
                    continue;

                float distanceSq = (hit.HitboxColliderPosition - origin).sqrMagnitude;
                int comparison = distanceSq.CompareTo(nearestDistanceSq);
                
                if(distanceSq <= DeadZone || comparison > 0)
                    continue;
                
                if(comparison == 0 &&
                   nearestTarget &&
                   root.Object.Id.Raw >= nearestTarget.Object.Id.Raw)
                    continue;

                nearestTarget = root;
                nearestDistanceSq = distanceSq;
            }
            
            Target = nearestTarget;
            return nearestTarget != null;
        }

        private void CancelPreparation()
        {
            Target = null;
            _weapon.CancelFire();
        }
        
        private bool IsValidTarget(HitboxRoot root)
        {
            return root &&
                   root.StateBufferIsValid &&
                   root.Object != Object &&
                   root.HitboxRootActive &&
                   root.Hitboxes is { Length: > 0 } &&
                   root.Hitboxes[0] &&
                   root.Hitboxes[0].HitboxActive &&
                   root.TryGetBehaviour(out HealthComponent health) &&
                   health.IsAlive;
        }
    }
}