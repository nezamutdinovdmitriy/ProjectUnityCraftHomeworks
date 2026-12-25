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
        public event Action FireCanceled;
        public event Action<ShotData> Fired;

        [Header("Settings")]
        [SerializeField] private float _damage;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _range;
        [SerializeField] private LayerMask _hitMask;
        
        [Space]
        [Header("Timers")]
        [SerializeField]
        private float _fireDelay;
        [SerializeField] private float _fireCooldown;

        private ushort _localFireStartedCount;
        private ushort _localShotCount;
        private bool _wasPreparing;

        public bool IsPreparingShot => FireDelayTimer.IsRunning;
        public bool IsOnCooldown => !CooldownTimer.ExpiredOrNotRunning(Runner);
        public Vector3 FireOrigin => _firePoint.position;
        public float Range => _range;

        public LayerMask HitMask => _hitMask;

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
            _wasPreparing = false;
        }

        public override void Render()
        {
            base.Render();

            bool preparing = IsPreparingShot;
            bool newStart = FireStartedCount != _localFireStartedCount;
            bool released = ShotCount > _localShotCount;

            if (preparing && (!_wasPreparing || newStart))
                FireStarted?.Invoke();
            else if(_wasPreparing && !preparing && !released)
                FireCanceled?.Invoke();

            _wasPreparing = preparing;
            _localFireStartedCount = FireStartedCount;

            while (_localShotCount < ShotCount)
            {
                int index = _localShotCount % ShotBuffer.Length;
                ShotData data = ShotBuffer[index];
                
                Fired?.Invoke(data);
                _localShotCount++;
            }
        }
        
        public void CancelFire() => FireDelayTimer = default;

        public bool TryFire(Vector3 aimPoint)
        {
            if (!FireDelayTimer.Expired(Runner))
                return false;

            FireDelayTimer = default;
            
            ExecuteShot(aimPoint);
            
            return true;
        }

        public void StartFire()
        {
            if (IsPreparingShot || IsOnCooldown)
                return;
            
            FireDelayTimer = TickTimer.CreateFromSeconds(Runner, _fireDelay);
            FireStartedCount++;
        }

        private void ExecuteShot(Vector3 aimPoint)
        {
            HitboxManager hitboxManager = Runner.LagCompensation;
            
            Vector3 startPosition = _firePoint.position;
            Vector3 direction = (aimPoint - startPosition).normalized;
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