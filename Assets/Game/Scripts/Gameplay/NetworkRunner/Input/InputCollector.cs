using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class InputCollector : MonoBehaviour
    {
        private const string HorizontalAxis = "Horizontal";
        private const string VerticalAxis = "Vertical";

        private const KeyCode PlaceMineKey = KeyCode.Q;
        private const KeyCode PlaceTurretKey = KeyCode.E;

        [SerializeField] private NetworkEvents _networkEvents;

        private PlayerInputData _currentInput;
        private bool _shouldResetInput;

        private void OnEnable() => _networkEvents.OnInput.AddListener(OnInput);
        private void OnDisable() => _networkEvents.OnInput.RemoveListener(OnInput);

        private void Update()
        {
            if (_shouldResetInput)
            {
                // _currentPlayerInput.Buttons.Set(InputButton.Mine, false);
                // _currentPlayerInput.Buttons.Set(InputButton.Turret, false);
                
                _currentInput.Buttons = default;
                _shouldResetInput = false;
            }

            _currentInput.MoveDirection = new Vector3(
                Input.GetAxisRaw(HorizontalAxis), 0, Input.GetAxisRaw(VerticalAxis)).normalized;

            if (Input.GetKeyDown(PlaceMineKey))
                _currentInput.Buttons.Set(InputButton.Mine, true);

            if (Input.GetKeyDown(PlaceTurretKey))
                _currentInput.Buttons.Set(InputButton.Turret, true);
        }

        private void OnInput(NetworkRunner runner, NetworkInput input)
        {
            input.Set(_currentInput);
            _shouldResetInput = true;
        }
    }
}