using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class MovementView : MonoBehaviour
    {
        private static readonly int IsMoving = Animator.StringToHash(nameof(IsMoving)); 
        
        [SerializeField] private Animator _animator;
        [SerializeField] private MovementComponent _movementComponent;

        private void OnEnable()
        {
            _movementComponent.MoveDirectionChanged += OnMoveDirectionChanged;
        }

        private void OnDisable()
        {
            _movementComponent.MoveDirectionChanged -= OnMoveDirectionChanged;
        }

        private void OnMoveDirectionChanged()
        {
            _animator.SetBool(IsMoving, _movementComponent.IsMoving);
        }
    }
}