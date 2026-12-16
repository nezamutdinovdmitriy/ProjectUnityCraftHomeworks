using Game.Scopes;
using VContainer.Unity;

namespace Game.Player
{
    public sealed class PlayerFactory
    {
        private readonly LifetimeScope _lifetimeScope;

        public PlayerFactory(LifetimeScope lifetimeScope)
        {
            _lifetimeScope = lifetimeScope;
        }

        public PlayerScope Create(PlayerScope prefab)
        {
            PlayerScope instance = _lifetimeScope.CreateChildFromPrefab(prefab);
            
            instance.transform.SetParent(null, true);

            return instance;
        }
    }
}