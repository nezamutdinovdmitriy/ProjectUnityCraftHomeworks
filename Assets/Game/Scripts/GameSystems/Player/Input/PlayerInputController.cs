using Fusion;
using Game.Player;
using UnityEngine;
using VContainer;

namespace Game
{
    [DisallowMultipleComponent]
    public sealed class PlayerInputController : NetworkBehaviour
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

            if (!character || !GetInput(out InputData input))
                return;

            MovementComponent movement = character.GetBehaviour<MovementComponent>();
            FireAIComponent fireAI = character.GetBehaviour<FireAIComponent>();

            movement.MoveStep(input.MoveDirection, Runner.DeltaTime);
            fireAI.ProcessTick(movement);
        }
    }
}