using Game.Fsm;

namespace Gameplay
{
    public sealed class CanStartMatchCondition : ICondition
    {
        private readonly MatchConfig _config;
        private readonly PlayerManager _players;
        private readonly EnemyWaveController _wave;

        public CanStartMatchCondition(
            MatchConfig config,
            PlayerManager players,
            EnemyWaveController wave)
        {
            _config = config;
            _players = players;
            _wave = wave;
        }

        public bool IsMet()
        {
            return _players.StateBufferIsValid &&
                   _players.PlayerCount >= _config.RequiredPlayers &&
                   _wave.StateBufferIsValid &&
                   _wave.HasStateAuthority;
        }
    }
}