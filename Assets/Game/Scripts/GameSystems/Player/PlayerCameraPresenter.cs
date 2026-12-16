using Fusion;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;

namespace Game.Player
{
    [DisallowMultipleComponent]
    public class PlayerCameraPresenter : NetworkBehaviour
    {
        private PlayerCharacterProvider _characterProvider;
        private CinemachineCamera _camera;

        [Inject]
        public void Construct(
            PlayerCharacterProvider characterProvider,
            CinemachineCamera camera)
        {
            _characterProvider = characterProvider;
            _camera = camera;
        }

        public override void Render()
        {
            base.Render();

            if (!HasInputAuthority)
                return;

            NetworkObject character = _characterProvider.Character;

            Transform target = character ? character.transform : null;

            if (_camera.Follow != target)
                _camera.Follow = target;
        }
    }
}