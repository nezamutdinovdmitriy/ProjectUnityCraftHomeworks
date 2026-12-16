using Fusion;
using UnityEngine;

namespace Game
{
    [DisallowMultipleComponent]
    public sealed class PlayerInputController : NetworkBehaviour
    {
        [SerializeField] private NetworkObject _character;

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            if (_character == null || !GetInput(out InputData input))
                return;

            MovementComponent movement = _character.GetBehaviour<MovementComponent>();
            FireAIComponent fireAI = _character.GetBehaviour<FireAIComponent>();

            movement.MoveStep(input.MoveDirection, Runner.DeltaTime);
            fireAI.ProcessTick(movement);
        }
    }
}