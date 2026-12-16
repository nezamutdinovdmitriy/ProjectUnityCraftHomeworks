using Fusion;
using Fusion.LagCompensation;

namespace Game
{
    public struct FireData : INetworkStruct
    {
        public Vector3Compressed Start;
        public Vector3Compressed End;
        public HitType HitType;
    }
}