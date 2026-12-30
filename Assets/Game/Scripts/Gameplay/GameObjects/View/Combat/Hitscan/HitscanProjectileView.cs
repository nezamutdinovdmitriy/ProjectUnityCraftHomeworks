using Fusion;
using Game;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    public sealed class HitscanProjectileView : MonoBehaviour
    {
        [SerializeField] private GameObject _visual;
        [SerializeField] private ParticleSpawner _impactVfx;

        private HitscanWeapon _weapon;
        private NetworkBehaviourId _weaponId;
        private NetworkRunner _runner;

        private int _shotId;

        private void LateUpdate() => UpdateFlight();

        public void Play(HitscanWeapon weapon, int shotId)
        {
            _weapon = weapon;
            _weaponId = weapon.Id;
            _runner = weapon.Runner;

            _shotId = shotId;

            UpdateFlight();
        }

        private void UpdateFlight()
        {
            if (!_runner ||
                !_runner.IsRunning ||
                !_weapon ||
                !_weapon.StateBufferIsValid ||
                _weapon.Id != _weaponId)
            {
                Finish();
                return;
            }

            ref readonly ShotData shot = ref _weapon.GetShotOrEmpty(_shotId);

            if (shot.Result == ImpactResult.Empty)
            {
                Finish();
                return;
            }

            float renderTime = _weapon.Object.RenderTimeframe == RenderTimeframe.Local
                ? _runner.LocalRenderTime
                : _runner.RemoteRenderTime;

            float fireTime = shot.FireTick.Raw * _runner.DeltaTime;
            float impactTime = shot.ImpactTick.Raw * _runner.DeltaTime;

            if (renderTime < fireTime)
            {
                _visual.SetActive(false);
                return;
            }

            Vector3 startPosition = shot.Start;
            Vector3 endPosition = shot.End;
            
            Vector3 direction = endPosition - startPosition;

            if (direction.sqrMagnitude > 0.000001f)
                transform.rotation = Quaternion.LookRotation(direction);

            if (renderTime >= impactTime)
            {
                transform.position = endPosition;

                _visual.SetActive(false);

                if (shot.Result == ImpactResult.Pending)
                    return;
                
                if(shot.Result == ImpactResult.Hit && _impactVfx)
                    _impactVfx.Play();

                Finish();
                return;
            }

            float progress = Mathf.InverseLerp(fireTime, impactTime, renderTime);

            transform.position = Vector3.Lerp(startPosition, endPosition, progress);

            if (!_visual.activeSelf)
                _visual.SetActive(true);
        }

        private void Finish()
        {
            enabled = false;
            Destroy(gameObject);
        }
    }
}