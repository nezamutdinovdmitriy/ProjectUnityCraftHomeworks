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
            AutoFireComponent autoFire = character.GetBehaviour<AutoFireComponent>();

            movement.MoveStep(input.MoveDirection, Runner.DeltaTime);
            autoFire.ProcessTick(movement);
        }
    }
}