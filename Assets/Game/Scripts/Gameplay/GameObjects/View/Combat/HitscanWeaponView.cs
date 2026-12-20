using System;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class HitscanWeaponView : MonoBehaviour
    {
        private static readonly int Fire = Animator.StringToHash(nameof(Fire));
        
        [SerializeField] private HitscanWeapon _hitscanWeapon;
        [SerializeField] private ArrowView _arrowPrefab;
        [SerializeField] private Animator _animator;

        private void OnEnable()
        {
            _hitscanWeapon.Fired += OnFired;
            _hitscanWeapon.FireStarted += OnFireStarted;
        }

        private void OnDisable()
        {
            _hitscanWeapon.Fired -= OnFired;
            _hitscanWeapon.FireStarted -= OnFireStarted;
        }

        private void OnFireStarted()
        {
            _animator.SetTrigger(Fire);
        }

        private void OnFired(ShotData data)
        {
            ArrowView arrow = Instantiate(
                _arrowPrefab,
                data.Start,
                Quaternion.identity);

            arrow.Play(data);
        }
    }
}