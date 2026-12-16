using DG.Tweening;
using Fusion.LagCompensation;
using UnityEngine;

namespace Game
{
    [DisallowMultipleComponent]
    public class ArrowView : MonoBehaviour
    {
        private const float StoppingDistance = 0.001f;
        
        [SerializeField, Min(0f)]
        private float _speed;

        [SerializeField] private ParticleSystem _impactEffect;

        public void Play(FireData data)
        {
            Vector3 start = data.Start;
            Vector3 end = data.End;

            Vector3 direction = end - start;
            float distance = direction.magnitude;

            if (distance <= StoppingDistance)
            {
                Destroy(gameObject);
                return;
            }
            
            transform.SetPositionAndRotation(start, Quaternion.LookRotation(direction));

            float duration = distance / _speed;

            transform
                .DOMove(end, duration)
                .SetEase(Ease.Linear)
                .SetLink(gameObject)
                .OnComplete(() => OnFlightCompleted(data));
        }

        private void OnFlightCompleted(FireData data)
        {
            if (data.HitType != HitType.None && _impactEffect != null)
                Instantiate(_impactEffect, transform.position, Quaternion.identity);
            
            Destroy(gameObject);
        }
    }
}