using System;
using Fusion;
using VContainer.Unity;

namespace Gameplay
{
    public sealed class NetworkObjectScopeInitializer : IInitializable, IDisposable
    {
        private readonly NetworkRunner _runner;
        private readonly LifetimeScope _parentScope;

        public NetworkObjectScopeInitializer(NetworkRunner runner, LifetimeScope parentScope)
        {
            _runner = runner;
            _parentScope = parentScope;
        }

        public void Initialize() => _runner.ObjectAcquired += OnObjectAcquired;

        public void Dispose()
        {
            if (_runner)
                _runner.ObjectAcquired -= OnObjectAcquired;
        }

        private void OnObjectAcquired(NetworkRunner runner, NetworkObject networkObject)
        {
            if (!networkObject.TryGetComponent(out LifetimeScope scope) ||
                scope.Container != null)
                return;
            
            using (LifetimeScope.EnqueueParent(_parentScope))
                scope.Build();
        }
    }
}