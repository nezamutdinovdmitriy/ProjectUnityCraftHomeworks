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
        [SerializeField]
        private Transform _firePoint;
        [SerializeField] private LayerMask _hitMask;

        [SerializeField, Min(1)]
        private float _damage;

        [SerializeField, Min(0.05f)]
        private float _range;

        [SerializeField, Min(0.01f)]
        private float _fireSpeed;

        [Space]
        [Header("Timers")]
        [SerializeField]
        private float _fireDelay;
        [SerializeField] private float _fireCooldown;

        private ushort _localFireStartedCount;
        private ushort _localShotCount;
        private bool _wasPreparing;

        private DelayedDamageScheduler _damageScheduler;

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

            if (HasStateAuthority)
                _damageScheduler = Runner.GetComponent<DelayedDamageScheduler>();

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
            else if (_wasPreparing && !preparing && !released)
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
            Vector3 startPosition = FireOrigin;
            Vector3 direction = (aimPoint - startPosition).normalized;

            const HitOptions hitOptions = HitOptions.SubtickAccuracy | HitOptions.IgnoreInputAuthority;

            bool wasHit = Runner.LagCompensation.Raycast(
                startPosition,
                direction,
                _range,
                Object.InputAuthority,
                out LagCompensatedHit hit,
                _hitMask,
                hitOptions,
                preProcessRoots: FilterHitboxes);

            Vector3 endPosition = wasHit ? hit.Point : startPosition + direction * _range;

            float distance = Vector3.Distance(startPosition, endPosition);

            int flightTick = Mathf.Max(1, Mathf.CeilToInt(distance * Runner.TickRate / _fireSpeed));

            Tick fireTick = Runner.Tick;
            Tick impactTick = fireTick.Next(flightTick);

            if (HasStateAuthority && wasHit && hit.Hitbox)
            {
                NetworkId targetId = hit.Hitbox.Root.Object.Id;
                
                _damageScheduler.Schedule(targetId, impactTick, _damage);
            }

            ShotBuffer.Set(ShotCount % ShotBuffer.Length, new ShotData
            {
                Start = startPosition,
                End = endPosition,
                FireTick = fireTick,
                ImpactTick = impactTick
            });

            CooldownTimer = TickTimer.CreateFromSeconds(Runner, _fireCooldown);
            ShotCount++;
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