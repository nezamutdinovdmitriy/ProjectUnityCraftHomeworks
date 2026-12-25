using System;
using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class MovementComponent : NetworkBehaviour
    {
        public interface ICondition
        {
            bool IsMet();
        }
        
        public event Action MoveDirectionChanged;
        
        [SerializeField] private float _movementSpeed = 6f;

        [SerializeField] private float _rotationSpeed = 760f;
        [SerializeField] private float _rotationDeadZone = 0.001f;

        private ICondition _condition;
        
        [Networked, OnChangedRender(nameof(OnMoveDirectionChanged))]
        public Vector3 MoveDirection { get; private set; }

        public bool IsMoving => MoveDirection != Vector3.zero;

        public void SetCondition(ICondition condition) => _condition = condition;
        
        public void MoveStep(Vector3 direction, float deltaTime)
        {
            if (_condition != null && !_condition.IsMet())
            {
                Stop();
                return;
            }
            
            MoveDirection = direction;
            
            ApplyMovement(direction, deltaTime);
            RotateTowards(direction, deltaTime);
        }

        public void Stop() => MoveDirection = Vector3.zero;

        public void RotateTowards(Vector3 direction, float deltaTime)
        {
            if (direction.sqrMagnitude <= _rotationDeadZone * _rotationDeadZone)
                return;

            Quaternion lookRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                lookRotation,
                _rotationSpeed * deltaTime);
        }

        private void ApplyMovement(Vector3 direction, float deltaTime)
        {
            transform.position += direction * deltaTime * _movementSpeed;
        }

        private void OnMoveDirectionChanged() => MoveDirectionChanged?.Invoke();
    }
}