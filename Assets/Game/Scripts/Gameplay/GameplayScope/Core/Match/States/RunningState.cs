using Game.Fsm;
using UnityEngine;

namespace Gameplay.States
{
    public sealed class RunningState : IState
    {
        private readonly EnemyWaveController _wave;

        public RunningState(EnemyWaveController wave) => _wave = wave;

        public void Enter()
        {
            _wave.StartWave();
        }

        public void Exit() { }
    }
}