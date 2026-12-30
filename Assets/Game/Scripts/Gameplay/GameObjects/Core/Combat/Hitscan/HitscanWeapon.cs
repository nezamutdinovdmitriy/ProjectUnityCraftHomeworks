using System;
using System.Collections.Generic;
using Fusion;
using Fusion.LagCompensation;
using UnityEngine;

namespace Gameplay
{
    // ReSharper disable once UnassignedGetOnlyAutoProperty
    [DisallowMultipleComponent]
    public sealed class HitscanWeapon : NetworkBehaviour, IBeforeTick, IAutoFireWeapon
    {
        private const int BufferSize = 16;

        private static readonly ShotData EmptyShot = default;

        public event Action FireStarted;
        public event Action FireCanceled;
        public event Action<int> Fired;

        [Header("Settings")]
        [SerializeField]
        private Transform _firePoint;

        [SerializeField] private LayerMask _hitMask;

        [SerializeField, Min(1)]
        private float _damage;

        [SerializeField, Min(0.05f)]
        private float _range;

        [SerializeField, Min(0.01f)]
        private float _impactRadius = 0.05f;

        [SerializeField, Min(0.01f)]
        private float _fireSpeed;

        [Space(5), Header("Timers")]
        [SerializeField]
        private float _fireDelay;

        [SerializeField] private float _fireCooldown;

        private readonly List<LagCompensatedHit> _impactHits = new();
        private int _localFireStartedCount;
        private int _localShotCount;
        private bool _wasPreparing;

        public bool IsInitialized => true;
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
        private int FireStartedCount { get; set; }

        [Networked]
        private int ShotCount { get; set; }

        [Networked, Capacity(BufferSize)]
        private NetworkArray<ShotData> ShotBuffer { get; }

        private int NextIndex => ShotCount % BufferSize;
        private int OldestShotId => Mathf.Max(0, ShotCount - BufferSize);

        void IBeforeTick.BeforeTick()
        {
            int count = ShotCount;

            for (int shotId = OldestShotId; shotId < count; shotId++)
            {
                int index = shotId % BufferSize;

                ref ShotData shot = ref ShotBuffer.GetRef(index);

                if (shot.Result != ImpactResult.Pending ||
                    Runner.Tick < shot.ImpactTick)
                    continue;
                
                shot.Result = ResolveImpact(in shot);
            }
        }
        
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

            int count = ShotCount;
            
            bool preparing = IsPreparingShot;
            bool newStart = FireStartedCount != _localFireStartedCount;
            bool released = count > _localShotCount;

            if (preparing && (!_wasPreparing || newStart))
                FireStarted?.Invoke();
            else if (_wasPreparing && !preparing && !released)
                FireCanceled?.Invoke();

            _wasPreparing = preparing;
            _localFireStartedCount = FireStartedCount;

            _localShotCount = Mathf.Clamp(_localShotCount, OldestShotId, count);

            while (_localShotCount < count)
            {
                int shotId = _localShotCount;
                _localShotCount++;
                
                Fired?.Invoke(shotId);
            }
        }

        public void StartFire()
        {
            if (IsPreparingShot || IsOnCooldown)
                return;

            ref readonly ShotData next = ref ShotBuffer.GetRef(NextIndex);

            if (next.Result != ImpactResult.Empty &&
                (next.Result == ImpactResult.Pending ||
                 Runner.Tick <= next.ImpactTick))
                return;

            FireDelayTimer = TickTimer.CreateFromSeconds(Runner, _fireDelay);

            FireStartedCount++;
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

        public ref readonly ShotData GetShotOrEmpty(int shotId)
        {
            if (!StateBufferIsValid ||
                shotId < OldestShotId ||
                shotId >= ShotCount)
                return ref EmptyShot;

            return ref ShotBuffer.GetRef(shotId % BufferSize);
        }
        
        private void ExecuteShot(Vector3 aimPoint)
        {
            Vector3 startPosition = FireOrigin;
            Vector3 direction = (aimPoint - startPosition).normalized;

            const HitOptions options = HitOptions.SubtickAccuracy | HitOptions.IgnoreInputAuthority;

            bool wasHit = Runner.LagCompensation.Raycast(
                startPosition,
                direction,
                _range,
                Object.InputAuthority,
                out LagCompensatedHit hit,
                _hitMask,
                options,
                preProcessRoots: FilterHitboxes);

            Vector3 endPosition = wasHit ? hit.Point : startPosition + direction * _range;

            NetworkId targetId = wasHit && hit.Hitbox
                ? hit.Hitbox.Root.Object.Id
                : default;

            float distance = Vector3.Distance(startPosition, endPosition);

            int flightTick = Mathf.Max(1, Mathf.CeilToInt(distance * Runner.TickRate / _fireSpeed));

            ref ShotData slot = ref ShotBuffer.GetRef(NextIndex);

            slot = new ShotData
            {
                Start = startPosition,
                End = endPosition,

                FireTick = Runner.Tick,
                ImpactTick = Runner.Tick.Next(flightTick),

                TargetId = targetId,

                Result = targetId.IsValid
                    ? ImpactResult.Pending
                    : ImpactResult.Miss
            };

            ShotCount++;

            CooldownTimer = TickTimer.CreateFromSeconds(Runner, _fireCooldown);
        }
        
        private ImpactResult ResolveImpact(in ShotData shot)
        {
            if (!Runner.TryFindObject(shot.TargetId, out NetworkObject target) ||
                !target.TryGetBehaviour(out HealthComponent health) ||
                !health.IsAlive)
                return ImpactResult.Miss;
            
            const HitOptions options =
                HitOptions.SubtickAccuracy |
                HitOptions.IgnoreInputAuthority;
            
            Runner.LagCompensation.OverlapSphere(
                shot.End,
                _impactRadius,
                Object.InputAuthority,
                _impactHits,
                _hitMask,
                options,
                clearHits: true);
            
            foreach (LagCompensatedHit hit in _impactHits)
            {
                if (!hit.Hitbox || hit.Hitbox.Root.Object != target)
                    continue;

                if (HasStateAuthority)
                    health.Reduce(_damage);

                return ImpactResult.Hit;
            }

            return ImpactResult.Miss;
        }
        
        private void FilterHitboxes(
            Query query,
            HashSet<HitboxRoot> rootCandidates,
            HashSet<int> processedColliderIndices)
        {
            rootCandidates.RemoveWhere(root =>
                !root.TryGetBehaviour(out HealthComponent health) || !health.IsAlive);
        }
    }
}