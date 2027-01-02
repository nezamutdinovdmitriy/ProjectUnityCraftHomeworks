using Fusion;
using Game;
using UnityEngine;

namespace Gameplay
{
    public class PlayerCharacterSpawner
    {
        private static readonly NetworkRunner.OnBeforeSpawned s_OnBeforeSpawned = InitializeCharacter;
        
        private readonly NetworkPrefabRef _characterPrefab;
        private readonly SpawnPointProvider _spawnPointProvider;

        public PlayerCharacterSpawner(
            NetworkPrefabRef characterPrefab, 
            SpawnPointProvider spawnPointProvider)
        {
            _characterPrefab = characterPrefab;
            _spawnPointProvider = spawnPointProvider;
        }
        
        public void Spawn(NetworkObject playerObject)
        {
            PlayerCharacterProvider characterProvider = playerObject.GetBehaviour<PlayerCharacterProvider>();
            if (characterProvider.Character)
                return;

            Transform spawnPoint = _spawnPointProvider.GetRandomSpawnPoint();

            characterProvider.Character = playerObject.Runner.Spawn(
                _characterPrefab,
                spawnPoint.position,
                spawnPoint.rotation,
                playerObject.InputAuthority,
                onBeforeSpawned: s_OnBeforeSpawned);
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
        
        private static void InitializeCharacter(NetworkRunner runner, NetworkObject character)
        {
            character.GetComponent<HealthComponent>().Initialize();

            if (!character.TryGetComponent(out ProjectileWeapon weapon))
                return;

            if (!runner.TryGetPlayerObject(character.InputAuthority, out NetworkObject player) ||
                !player.TryGetComponent(out ProjectileWorld projectileWorld))
            {
                Debug.LogError($"Missing ProjectileWorld for player {character.InputAuthority}.",
                    character);
                
                return;
            }
            
            weapon.Initialize(projectileWorld);
        }
    }
}