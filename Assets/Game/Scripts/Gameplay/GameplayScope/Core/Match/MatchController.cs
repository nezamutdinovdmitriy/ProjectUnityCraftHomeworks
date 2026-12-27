using Fusion;
using Sirenix.OdinInspector;
using UnityEngine;
using VContainer;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class MatchController : NetworkBehaviour
    {
        [SerializeField, Min(1)]
        private int _requiredPlayers = 2;

        private PlayerManager _playerManager;
        private EnemyWaveController _wave;

        [Networked, HideInEditorMode]
        public MatchState State { get; private set; }

        [Inject]
        public void Construct(PlayerManager playerManager, EnemyWaveController wave)
        {
            _playerManager = playerManager;
            _wave = wave;
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();
            
            if(!HasStateAuthority)
                return;

            if (State != MatchState.WaitingForPlayers)
                return;

            if (_playerManager.PlayerCount < _requiredPlayers)
                return;

            State = MatchState.Running;
            
            _wave.StartWave();
        }
    }
}