using UnityEngine;

namespace Gameplay
{
    public interface IAutoFireWeapon
    {
        bool IsInitialized { get; }
        
        bool IsPreparingShot { get; }
        
        bool IsOnCooldown { get; }

        Vector3 FireOrigin { get; }

        float Range { get; }

        LayerMask HitMask { get; }

        void StartFire();

        void CancelFire();

        bool TryFire(Vector3 aimPoint);
    }
}