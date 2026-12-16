using Fusion;
using UnityEngine;

namespace Game
{
    public struct InputData : INetworkInput
    {
        public Vector3 MoveDirection;
        public NetworkButtons Buttons;
    }
}