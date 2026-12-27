using UnityEngine;

namespace Game
{
    public sealed class ParticleSpawner : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _effectPrefab;
        [SerializeField] private Transform _playPoint;

        public void Play()
        {
            ParticleSystem effect = Instantiate(_effectPrefab, _playPoint.position, _playPoint.rotation, null);
            effect.Play(withChildren: true);
        }
    }
}