using System;
using System.Collections.Generic;
using Fusion;
using Fusion.LagCompensation;
using UnityEngine;

namespace Game
{
    // ReSharper disable once UnassignedGetOnlyAutoProperty
    [DisallowMultipleComponent]
    public sealed class FireComponent : NetworkBehaviour
    {
        public event Action FireStarted;
        public event Action<FireData> Fired;

        [Header("Settings")]
        [SerializeField] private float _damage;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _fireDistance;
        [SerializeField] private LayerMask _hitMask;

        [Networked]
        public Vector3 FireAimPoint { get; private set; }
        
        [Space]
        [Header("Timers")]
        [SerializeField]
        private float _fireDelay;
        [SerializeField] private float _fireCooldown;

        private ushort _localStartedEventsCounter;
        private ushort _localFireEventsCounter;

        public bool IsFireStarted => FireDelayTimestamp.IsRunning;
        public bool IsOnCooldown => !FireCooldownTimestamp.ExpiredOrNotRunning(Runner);
        public Vector3 FireOrigin => _firePoint.position;
        public float FireDistance => _fireDistance;

        [Networked]
        private TickTimer FireDelayTimestamp { get; set; }

        [Networked]
        private TickTimer FireCooldownTimestamp { get; set; }

        [Networked]
        private ushort NetworkStartedEventsCounter { get; set; }

        [Networked]
        private ushort NetworkFireEventsCounter { get; set; }

        [Networked, Capacity(16)]
        private NetworkArray<FireData> FireDataArray { get; }

        public override void Spawned()
        {
            base.Spawned();

            _localStartedEventsCounter = NetworkStartedEventsCounter;
            _localFireEventsCounter = NetworkFireEventsCounter;

        }

        public override void Render()
        {
            base.Render();

            while (_localStartedEventsCounter < NetworkStartedEventsCounter)
            {
                FireStarted?.Invoke();
                _localStartedEventsCounter++;
            }

            while (_localFireEventsCounter < NetworkFireEventsCounter)
            {
                int index = _localFireEventsCounter % FireDataArray.Length;
                FireData data = FireDataArray[index];
                
                Fired?.Invoke(data);
                _localFireEventsCounter++;
            }
        }

        public void CancelPendingFire()
        {
            FireDelayTimestamp = default;
        }

        public void TryFinishFire()
        {
            if (!FireDelayTimestamp.Expired(Runner))
                return;

            FireDelayTimestamp = default;
            FireInternal();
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

        public void Fire(Vector3 aimPoint)
        {
            if (IsFireStarted || IsOnCooldown)
                return;

            FireAimPoint = aimPoint;
            
            FireDelayTimestamp = TickTimer.CreateFromSeconds(Runner, _fireDelay);
            NetworkStartedEventsCounter++;
        }

        private void FireInternal()
        {
            HitboxManager hitboxManager = Runner.LagCompensation;
            Vector3 startPosition = _firePoint.position;
            Vector3 direction = (FireAimPoint - startPosition).normalized;
            Vector3 endPosition;

            const HitOptions hitOptions =
                HitOptions.SubtickAccuracy |
                HitOptions.IgnoreInputAuthority;
                //HitOptions.IncludePhysX;
            
            bool wasHit = hitboxManager.Raycast(
                startPosition,
                direction,
                _fireDistance,
                Object.InputAuthority,
                out LagCompensatedHit hit,
                _hitMask,
                hitOptions,
                preProcessRoots: PreProcessHitboxes);

            if (wasHit)
            {
                HitType hitType = hit.Type;
                DealDamage(hit);
                endPosition = hit.Point;
            }
            else
            {
                endPosition = startPosition + direction * _fireDistance;
            }

            int index = NetworkFireEventsCounter % FireDataArray.Length;
            FireDataArray.Set(index, new FireData
            {
                Start = startPosition,
                End = endPosition,
                HitType = hit.Type
            });
            
            FireCooldownTimestamp = TickTimer.CreateFromSeconds(Runner, _fireCooldown);
            NetworkFireEventsCounter++;
        }

        private void DealDamage(LagCompensatedHit hit)
        {
            Hitbox hitbox = hit.Hitbox;

            if (hitbox == null)
                return;

            HealthComponent health = hitbox.GetComponentInParent<HealthComponent>();
            health.Reduce(_damage);
        }

        private void PreProcessHitboxes(
            Query query,
            HashSet<HitboxRoot> rootCandidates,
            HashSet<int> processedColliderIndices)
        {
            rootCandidates.RemoveWhere(hitboxRoot => 
                !hitboxRoot.TryGetBehaviour(out HealthComponent health) || !health.IsAlive);
        }
        
    }
}