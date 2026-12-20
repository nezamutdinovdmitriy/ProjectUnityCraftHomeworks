using UnityEngine;
using VContainer.Unity;

namespace Game.App
{
    [DisallowMultipleComponent, DefaultExecutionOrder(-10000)]
    public sealed class AppBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            VContainerSettings.Instance.GetOrCreateRootLifetimeScopeInstance();
        }
    }
}