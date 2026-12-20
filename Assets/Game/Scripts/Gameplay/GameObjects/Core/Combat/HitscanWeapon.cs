using System;
using System.Collections.Generic;
using Fusion;
using Fusion.LagCompensation;
using UnityEngine;

namespace Gameplay
{
    // ReSharper disable once UnassignedGetOnlyAutoProperty
    [DisallowMultipleComponent]
    public sealed class HitscanWeapon : NetworkBehaviour
    {
        public event Action FireStarted;
        public event Action<ShotData> Fired;

        [Header("Settings")]
        [SerializeField] private float _damage;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _range;
        [SerializeField] private LayerMask _hitMask;

        [Networked]
        public Vector3 AimPoint { get; private set; }
        
        [Space]
        [Header("Timers")]
        [SerializeField]
        private float _fireDelay;
        [SerializeField] private float _fireCooldown;

        private ushort _localFireStartedCount;
        private ushort _localShotCount;

        public bool IsPreparingShot => FireDelayTimer.IsRunning;
        public bool IsOnCooldown => !CooldownTimer.ExpiredOrNotRunning(Runner);
        public Vector3 FireOrigin => _firePoint.position;
        public float Range => _range;

        [Networked]
        private TickTimer FireDelayTimer { get; set; }

        [Networked]
        private TickTimer CooldownTimer { get; set; }

        [Networked]
        private ushort FireStartedCount { get; set; }

        [Networked]
        private ushort ShotCount { get; set; }

        [Networked, Capacity(16)]
        private NetworkArray<ShotData> ShotBuffer { get; }

        public override void Spawned()
        {
            base.Spawned();

            _localFireStartedCount = FireStartedCount;
            _localShotCount = ShotCount;

        }

        public override void Render()
        {
            base.Render();

            while (_localFireStartedCount < FireStartedCount)
            {
                FireStarted?.Invoke();
                _localFireStartedCount++;
            }

            while (_localShotCount < ShotCount)
            {
                int index = _localShotCount % ShotBuffer.Length;
                ShotData data = ShotBuffer[index];
                
                Fired?.Invoke(data);
                _localShotCount++;
            }
        }

        public void CancelFire()
        {
            FireDelayTimer = default;
        }

        public bool TryFire()
        {
            if (!FireDelayTimer.Expired(Runner))
                return false;

            FireDelayTimer = default;
            ExecuteShot();
            
            return true;
        }
        
        // public override void FixedUpdateNetwork()
        // {
        //     base.FixedUpdateNetwork();
        //
        //     if (!FireDelayTimestamp.Expired(Runner))
        //         return;
        //     
        //     FireDelayTimestamp = default;
        //     FireInternal();
        // }

        public void StartFire(Vector3 aimPoint)
        {
            if (IsPreparingShot || IsOnCooldown)
                return;

            AimPoint = aimPoint;
            
            FireDelayTimer = TickTimer.CreateFromSeconds(Runner, _fireDelay);
            FireStartedCount++;
        }

        private void ExecuteShot()
        {
            HitboxManager hitboxManager = Runner.LagCompensation;
            Vector3 startPosition = _firePoint.position;
            Vector3 direction = (AimPoint - startPosition).normalized;
            Vector3 endPosition;

            const HitOptions hitOptions =
                HitOptions.SubtickAccuracy |
                HitOptions.IgnoreInputAuthority;
                //HitOptions.IncludePhysX;
            
            bool wasHit = hitboxManager.Raycast(
                startPosition,
                direction,
                _range,
                Object.InputAuthority,
                out LagCompensatedHit hit,
                _hitMask,
                hitOptions,
                preProcessRoots: FilterHitboxes);

            if (wasHit)
            {
                HitType hitType = hit.Type;
                ApplyDamage(hit);
                endPosition = hit.Point;
            }
            else
            {
                endPosition = startPosition + direction * _range;
            }

            int index = ShotCount % ShotBuffer.Length;
            ShotBuffer.Set(index, new ShotData
            {
                Start = startPosition,
                End = endPosition,
                HitType = hit.Type
            });
            
            CooldownTimer = TickTimer.CreateFromSeconds(Runner, _fireCooldown);
            ShotCount++;
        }

        private void ApplyDamage(LagCompensatedHit hit)
        {
            Hitbox hitbox = hit.Hitbox;

            if (hitbox == null)
                return;

            HealthComponent health = hitbox.GetComponentInParent<HealthComponent>();
            health.Reduce(_damage);
        }

        private void FilterHitboxes(
            Query query,
            HashSet<HitboxRoot> rootCandidates,
            HashSet<int> processedColliderIndices)
        {
            rootCandidates.RemoveWhere(hitboxRoot => 
                !hitboxRoot.TryGetBehaviour(out HealthComponent health) || !health.IsAlive);
        }
        
    }
}