using Fusion;
using UnityEngine;

namespace Game.Player
{
    public class PlayerCharacterSpawner
    {
        private readonly NetworkPrefabRef _characterPrefab;
        private readonly SpawnPointService _spawnPointService;

        public PlayerCharacterSpawner(
            NetworkPrefabRef characterPrefab, 
            SpawnPointService spawnPointService)
        {
            _characterPrefab = characterPrefab;
            _spawnPointService = spawnPointService;
        }

        public static void OnBeforeSpawned(NetworkRunner runner, NetworkObject character)
        {
            character.GetComponent<HealthComponent>().Initialize();
        }
        
        public void Spawn(NetworkObject playerObject)
        {
            PlayerCharacterProvider characterProvider = playerObject.GetBehaviour<PlayerCharacterProvider>();
            if (characterProvider.Character)
                return;

            Transform spawnPoint = _spawnPointService.GetRandomSpawnPoint();

            characterProvider.Character = playerObject.Runner.Spawn(
                _characterPrefab,
                spawnPoint.position,
                spawnPoint.rotation,
                playerObject.InputAuthority,
                onBeforeSpawned: OnBeforeSpawned);
        }

        public void Despawn(NetworkObject playerObject)
        {
            PlayerCharacterProvider characterProvider = playerObject.GetBehaviour<PlayerCharacterProvider>();

            NetworkObject character = characterProvider.Character;
            if (!character)
                return;

            characterProvider.Character = null;
            playerObject.Runner.Despawn(character);
        }
    }
}