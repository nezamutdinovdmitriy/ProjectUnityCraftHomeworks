using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class ProjectileWeapon : NetworkBehaviour, IAutoFireWeapon
    {
        [Header("Settings")]
        [SerializeField] private Transform _firePoint;

        [SerializeField, Min(0f)]
        private float _fireDelay = 0.33f;

        [SerializeField, Min(0f)]
        private float _fireCooldown = 0.833f;

        private int _fireDelayTicks;
        private int _fireCooldownTicks;

        [Networked]
        private ProjectileWorld ProjectileWorld { get; set; }

        [Networked]
        private TickTimer FireDelayTimer { get; set; }

        [Networked]
        private TickTimer CooldownTimer { get; set; }

        public float FireDelay => _fireDelay;

        public bool IsInitialized => ProjectileWorld != null;

        public int? AttackStartTick => FireDelayTimer.IsRunning
            ? FireDelayTimer.TargetTick - _fireDelayTicks
            : null;

        public int? LastFireTick => CooldownTimer.IsRunning
            ? CooldownTimer.TargetTick - _fireCooldownTicks
            : null;

        public bool IsPreparingShot =>
            AttackStartTick.HasValue &&
            (!LastFireTick.HasValue || AttackStartTick > LastFireTick);

        public bool IsOnCooldown => !CooldownTimer.ExpiredOrNotRunning(Runner);

        public Vector3 FireOrigin => _firePoint.position;
        public float Range => ProjectileWorld.Config.Range;
        public LayerMask HitMask => ProjectileWorld.Config.HitMask;

        public void Initialize(ProjectileWorld projectileWorld)
        {
            ProjectileWorld = projectileWorld;
        }

        public override void Spawned()
        {
            base.Spawned();
            
            _fireDelayTicks = Mathf.CeilToInt(_fireDelay / Runner.DeltaTime);
            _fireCooldownTicks = Mathf.CeilToInt(_fireCooldown / Runner.DeltaTime);
        }

        public void StartFire()
        {
            if (IsPreparingShot || IsOnCooldown || !ProjectileWorld.CanLaunch)
                return;

            FireDelayTimer = TickTimer.CreateFromTicks(Runner, _fireDelayTicks);
        }

        public void CancelFire() => FireDelayTimer = default;

        public bool TryFire(Vector3 aimPoint)
        {
            if (!IsPreparingShot || !FireDelayTimer.Expired(Runner))
                return false;

            Vector3 origin = FireOrigin;

            Vector3 direction = aimPoint - origin;
            
            if (!ProjectileWorld.TryLaunch(origin, direction))
            {
                CancelFire();
                return false;
            }
            
            CooldownTimer = TickTimer.CreateFromTicks(
                Runner,
                _fireCooldownTicks);

            return true;
        }
    }
}