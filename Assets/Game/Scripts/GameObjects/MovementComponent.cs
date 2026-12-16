using System;
using Fusion;
using UnityEngine;

namespace Game
{
    [DisallowMultipleComponent]
    public sealed class MovementComponent : NetworkBehaviour
    {
        public event Action MoveDirectionChanged;
        
        [SerializeField] private float _movementSpeed = 6f;

        [SerializeField] private float _rotationSpeed = 760f;
        [SerializeField] private float _rotationDeadZone = 0.001f;

        [Networked, OnChangedRender(nameof(OnDirectionChanged))]
        public Vector3 Direction { get; private set; }

        public bool IsMoving => Direction != Vector3.zero;

        public void MoveStep(Vector3 direction, float deltaTime)
        {
            Direction = direction;
            
            MovementProcess(direction, deltaTime);
            RotationProcess(direction, deltaTime);
        }

        public void RotationProcess(Vector3 direction, float deltaTime)
        {
            if (direction.sqrMagnitude <= _rotationDeadZone * _rotationDeadZone)
                return;

            Quaternion lookRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                lookRotation,
                _rotationSpeed * deltaTime);
        }

        private void MovementProcess(Vector3 direction, float deltaTime)
        {
            transform.position += direction * deltaTime * _movementSpeed;
        }

        private void OnDirectionChanged() => MoveDirectionChanged?.Invoke();
    }
}