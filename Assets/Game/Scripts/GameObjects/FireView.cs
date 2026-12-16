using System;
using UnityEngine;

namespace Game
{
    [DisallowMultipleComponent]
    public sealed class FireView : MonoBehaviour
    {
        private static readonly int Fire = Animator.StringToHash(nameof(Fire));
        
        [SerializeField] private FireComponent _fireComponent;
        [SerializeField] private ArrowView _arrowPrefab;
        [SerializeField] private Animator _animator;

        private void OnEnable()
        {
            _fireComponent.Fired += OnFired;
            _fireComponent.FireStarted += OnFireStarted;
        }

        private void OnDisable()
        {
            _fireComponent.Fired -= OnFired;
            _fireComponent.FireStarted -= OnFireStarted;
        }

        private void OnFireStarted()
        {
            _animator.SetTrigger(Fire);
        }

        private void OnFired(FireData data)
        {
            ArrowView arrow = Instantiate(
                _arrowPrefab,
                data.Start,
                Quaternion.identity);

            arrow.Play(data);
        }
    }
}