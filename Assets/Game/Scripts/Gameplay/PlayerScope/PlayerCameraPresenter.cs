using System;
using Fusion;
using Unity.Cinemachine;
using UnityEngine;
using VContainer.Unity;

namespace Gameplay
{
    public class PlayerCameraPresenter : ILateTickable, IDisposable
    {
        private readonly PlayerCharacterProvider _characterProvider;
        private readonly CinemachineCamera _camera;

        private Transform _followTarget;

        public PlayerCameraPresenter(
            PlayerCharacterProvider characterProvider,
            CinemachineCamera camera)
        {
            _characterProvider = characterProvider;
            _camera = camera;
        }
        
        public void LateTick()
        {
            if (!_characterProvider.StateBufferIsValid ||
                !_characterProvider.HasInputAuthority)
            {
                ClearTarget();
                return;
            }

            NetworkObject character = _characterProvider.Character;
            Transform target = character ? character.transform : null;

            if (_camera.Follow == target)
                return;

            _followTarget = target;
            _camera.Follow = target;
        }

        public void Dispose() => ClearTarget();

        private void ClearTarget()
        {
            if (_followTarget && _camera && _camera.Follow == _followTarget)
                _camera.Follow = null;

            _followTarget = null;
        }
    }
}