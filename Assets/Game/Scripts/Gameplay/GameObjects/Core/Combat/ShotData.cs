using Fusion;

namespace Gameplay
{
    public struct ShotData : INetworkStruct
    {
        public Vector3Compressed Start;
        public Vector3Compressed End;

        public Tick FireTick;
        public Tick ImpactTick;

        public NetworkId TargetId;
        public ImpactResult Result;
    }
}