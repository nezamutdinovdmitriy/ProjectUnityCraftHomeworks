using Fusion;
using UnityEngine;

namespace Gameplay
{
    public struct ProjectileData : INetworkStruct
    {
        public Tick FireTick;
        public Tick EndTick;
        
        public Vector3Compressed Origin;
        public Vector3Compressed EndPosition;
        public Vector3Compressed Direction;

        public ProjectileState State;

        public readonly Vector3 PositionAt(
            float elapsedSeconds,
            float speed,
            float range)
        {
            return PositionAt(elapsedSeconds, speed, range, out _);
        }
        
        public readonly Vector3 PositionAt(
            float elapsedSeconds,
            float speed,
            float range,
            out bool hasReachedMaxRange)
        {
            Vector3 origin = Origin;

            float distance = Mathf.Clamp(
                elapsedSeconds * speed,
                0f,
                range);

            hasReachedMaxRange = distance >= range;
            
            if (State is ProjectileState.Hit or ProjectileState.Expired)
            {
                Vector3 end = EndPosition;

                float distanceSq = distance * distance;
                float sqrMagnitude = (end - origin).sqrMagnitude;
                
                if (distanceSq >= sqrMagnitude)
                    return end;
            }

            Vector3 direction = Direction;

            return origin + direction.normalized * distance;
        }
    }
}