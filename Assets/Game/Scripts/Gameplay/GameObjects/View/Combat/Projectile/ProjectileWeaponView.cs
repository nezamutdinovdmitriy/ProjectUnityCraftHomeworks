using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ProjectileWeapon))]
    public sealed class ProjectileWeaponView : NetworkBehaviour
    {
        private static readonly int IsAttacking = Animator.StringToHash(nameof(IsAttacking));
        private static readonly int AttackTime = Animator.StringToHash(nameof(AttackTime));

        [SerializeField] private Animator _animator;
        [SerializeField] private AnimationClip _attackClip;

        [SerializeField, Min(1)]
        private int _releaseFrame = 10;

        [SerializeField] private ProjectileWeapon _weapon;

        private float _releaseTime;
        private float _holdTime;

        private bool _wasAttacking;

        public override void Spawned()
        {
            base.Spawned();

            _releaseTime = _releaseFrame / _attackClip.frameRate;
            _holdTime = (_releaseTime - 1) / _attackClip.frameRate;
        }

        public override void Render()
        {
            base.Render();
            
            float renderTime = Object.RenderTime;

            if (Object.RenderTimeframe == RenderTimeframe.Local)
                renderTime += Runner.DeltaTime;

            float? clipTime = GetClipTime(renderTime);

            bool active = clipTime.HasValue && clipTime.Value < _attackClip.length;

            if (active)
                _animator.SetFloat(AttackTime, clipTime.Value / _attackClip.length);

            if (_wasAttacking == active)
                return;

            _wasAttacking = active;
            _animator.SetBool(IsAttacking, active);
        }

        private float? GetClipTime(float time)
        {
            if (_weapon.AttackStartTick is not { } startTick)
                return null;

            float deltaTime = Runner.DeltaTime;
            float elapsed = time - startTick * deltaTime;

            if (elapsed < 0f)
                return null;

            if (!_weapon.IsPreparingShot &&
                _weapon.LastFireTick is { } releaseTick)
            {
                float sinceRelease = time - releaseTick * deltaTime;

                if (sinceRelease >= 0f)
                    return _releaseTime + sinceRelease;
            }

            float duration = _weapon.FireDelay;

            if (duration <= 0f)
                return _holdTime;

            return Mathf.Clamp01(elapsed / duration) * _holdTime;
        }
    }
}