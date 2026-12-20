using Fusion;
using UnityEngine;

namespace Gameplay
{
    public struct PlayerInputData : INetworkInput
    {
        public Vector3 MoveDirection;
        public NetworkButtons Buttons;
    }
}