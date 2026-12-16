using Fusion;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Player
{
    [DisallowMultipleComponent]
    public class PlayerCharacterProvider : NetworkBehaviour
    {
        [Networked, HideInEditorMode]
        public NetworkObject Character { get; set; }
    }
}