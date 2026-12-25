using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class HitscanWeaponView : MonoBehaviour
    {
        private static readonly int Fire = Animator.StringToHash(nameof(Fire));
        private static readonly int CancelFire = Animator.StringToHash(nameof(CancelFire));
        
        [SerializeField] private HitscanWeapon _hitscanWeapon;
        [SerializeField] private HitscanProjectileView _hitscanProjectilePrefab;
        [SerializeField] private Animator _animator;

        private void OnEnable()
        {
            _hitscanWeapon.Fired += OnFired;
            _hitscanWeapon.FireStarted += OnFireStarted;
            _hitscanWeapon.FireCanceled += OnFireCanceled;
        }

        private void OnDisable()
        {
            _hitscanWeapon.Fired -= OnFired;
            _hitscanWeapon.FireStarted -= OnFireStarted;
            _hitscanWeapon.FireCanceled -= OnFireCanceled;
        }

        private void OnFireCanceled()
        {
            _animator.ResetTrigger(Fire);
            _animator.SetTrigger(CancelFire);
        }

        private void OnFireStarted()
        {
            _animator.ResetTrigger(CancelFire);
            _animator.SetTrigger(Fire);
        }

        private void OnFired(ShotData data)
        {
            HitscanProjectileView hitscanProjectile = Instantiate(
                _hitscanProjectilePrefab,
                data.Start,
                Quaternion.identity);

            hitscanProjectile.Play(data, _hitscanWeapon.Runner, _hitscanWeapon.Object.RenderTimeframe);
        }
    }
}