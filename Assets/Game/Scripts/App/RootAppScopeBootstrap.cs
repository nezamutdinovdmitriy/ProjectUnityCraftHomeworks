using UnityEngine;
using VContainer.Unity;

namespace Game.Scripts.App
{
    [DisallowMultipleComponent, DefaultExecutionOrder(-10000)]
    public sealed class RootAppScopeBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            VContainerSettings.Instance.GetOrCreateRootLifetimeScopeInstance();
        }
    }
}