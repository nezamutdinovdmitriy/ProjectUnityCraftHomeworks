using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(
        fileName = "Match Config",
        menuName = "Game/New Match Config")]
    public class MatchConfig : ScriptableObject
    {
        [SerializeField, Min(1)]
        private int _requiredPlayers = 2;

        public int RequiredPlayers => _requiredPlayers;
    }
}