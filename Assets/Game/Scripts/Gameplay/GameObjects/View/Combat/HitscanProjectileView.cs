using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class HitscanProjectileView : MonoBehaviour
    {
        [SerializeField] private GameObject _visual;

        private NetworkRunner _runner;
        private RenderTimeframe _timeframe;

        private Vector3 _startPosition;
        private Vector3 _endPosition;

        private float _fireTime;
        private float _impactTime;

        private void LateUpdate() => UpdateFlight();

        public void Play(
            ShotData shot,
            NetworkRunner runner,
            RenderTimeframe timeframe)
        {
            _runner = runner;
            _timeframe = timeframe;

            _startPosition = shot.Start;
            _endPosition = shot.End;

            float tickDuration = runner.DeltaTime;

            _fireTime = shot.FireTick.Raw * tickDuration;
            _impactTime = shot.ImpactTick.Raw * tickDuration;

            Vector3 direction = _endPosition - _startPosition;

            if (direction != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(direction);

            UpdateFlight();
        }

        private void UpdateFlight()
        {
            if (!_runner || !_runner.IsRunning)
            {
                Destroy(gameObject);
                return;
            }

            float renderTime = _timeframe == RenderTimeframe.Local
                ? _runner.LocalRenderTime
                : _runner.RemoteRenderTime;

            if (renderTime < _fireTime)
            {
                _visual.SetActive(false);
                return;
            }
            
            if (renderTime >= _impactTime)
            {
                OnFlightCompleted();
                return;
            }

            float progress = Mathf.InverseLerp(_fireTime, _impactTime, renderTime);

            transform.position = Vector3.Lerp(_startPosition, _endPosition, progress);
            
            if(!_visual.activeSelf)
                _visual.SetActive(true);
        }

        private void OnFlightCompleted()
        {
            enabled = false;
            transform.position = _endPosition;
            
            Destroy(gameObject);
        }
    }
}