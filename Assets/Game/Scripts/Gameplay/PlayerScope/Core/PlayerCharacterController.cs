using Fusion;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class PlayerCharacterController : NetworkBehaviour
    {
        private PlayerCharacterProvider _characterProvider;

        private NetworkObject _boundCharacter;

        private MovementComponent _movement;
        private AutoFireComponent _autoFire;
        
        [Inject]
        public void Construct(PlayerCharacterProvider characterProvider)
        {
            _characterProvider = characterProvider;
        }
        
        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            NetworkObject character = _characterProvider.Character;

            if (!character || !GetInput(out PlayerInputData input))
                return;

            if (_boundCharacter != character)
                BindCharacter(character);
            
            _movement.MoveStep(input.MoveDirection, Runner.DeltaTime);
            _autoFire.ProcessTick(_movement);
        }

        private void BindCharacter(NetworkObject character)
        {
            _movement = character.GetBehaviour<MovementComponent>();
            _autoFire = character.GetBehaviour<AutoFireComponent>();

            _boundCharacter = character;
        }
    }
}