using Fusion;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class PlayerCharacterProvider : NetworkBehaviour
    {
        [Networked, HideInEditorMode]
        public NetworkObject Character { get; set; }
    }
}