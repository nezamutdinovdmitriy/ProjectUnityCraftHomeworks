using Fusion;
using UnityEngine;

namespace Game
{
    [DisallowMultipleComponent]
    public sealed class InputPolling : MonoBehaviour, INetworkInput
    {
        private const string HorizontalAxisKey = "Horizontal";
        private const string VerticalAxisKey = "Vertical";

        private const KeyCode MineKey = KeyCode.Q;
        private const KeyCode TurretKey = KeyCode.E;

        [SerializeField] private NetworkEvents _networkEvents;

        private InputData _currentInput;
        private bool _resetInput;

        private void OnEnable() => _networkEvents.OnInput.AddListener(OnInput);
        private void OnDisable() => _networkEvents.OnInput.RemoveListener(OnInput);

        private void Update()
        {
            if (_resetInput)
            {
                _currentInput.Buttons.Set(InputKeys.Mine, false);
                _currentInput.Buttons.Set(InputKeys.Turret, false);

                _resetInput = false;
            }

            _currentInput.MoveDirection = new Vector3(
                Input.GetAxisRaw(HorizontalAxisKey), 0, Input.GetAxisRaw(VerticalAxisKey)).normalized;

            if (Input.GetKeyDown(MineKey))
                _currentInput.Buttons.Set(InputKeys.Mine, true);

            if (Input.GetKeyDown(TurretKey))
                _currentInput.Buttons.Set(InputKeys.Turret, true);
        }

        private void OnInput(NetworkRunner runner, NetworkInput input)
        {
            input.Set(_currentInput);
            _resetInput = true;
        }
    }
}