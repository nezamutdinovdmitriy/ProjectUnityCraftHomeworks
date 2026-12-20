using Fusion;
using Game;
using Gameplay;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class PlayerCharacterController : NetworkBehaviour
    {
        private PlayerCharacterProvider _characterProvider;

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

            MovementComponent movement = character.GetBehaviour<MovementComponent>();
            AutoFireController autoFireController = character.GetBehaviour<AutoFireController>();

            movement.MoveStep(input.MoveDirection, Runner.DeltaTime);
            autoFireController.ProcessTick(movement);
        }
    }
}