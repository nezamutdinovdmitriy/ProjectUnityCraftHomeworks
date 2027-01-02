using Fusion;
using UnityEngine;

namespace Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ProjectileWorld))]
    public sealed class ProjectileWorldView : NetworkBehaviour
    {
        [SerializeField] private ProjectileView _prefab;

        private ProjectileWorld _world;
        private ProjectileConfig _config;

        private ProjectileView[] _views;
        private int?[] _playedFireTicks;

        private float _lifetime;

        public override void Spawned()
        {
            base.Spawned();
            
            _world = GetComponent<ProjectileWorld>();

            _config = _world.Config;
            _lifetime = _config.Lifetime;

            _views = new ProjectileView[_world.Capacity];
            _playedFireTicks = new int?[_world.Capacity];

            float time = GetRenderTime();

            for (int i = 0; i < _views.Length; i++)
            {
                ProjectileData projectile = _world.GetProjectile(i);

                if (projectile.State == ProjectileState.Hit &&
                    projectile.EndTick.Raw * Runner.DeltaTime <= time)
                {
                    _playedFireTicks[i] = projectile.FireTick.Raw;
                }
            }
        }
        
        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
            
            if (_views == null)
                return;

            for (int i = 0; i < _views.Length; i++)
                Release(ref _views[i]);
        }

        public override void Render()
        {
            base.Render();
            
            float time = GetRenderTime();
            float deltaTime = Runner.DeltaTime;

            for (int i = 0; i < _views.Length; i++)
            {
                ProjectileData projectile = _world.GetProjectile(i);

                RenderProjectile(i, in projectile, time, deltaTime);
            }
        }
        
        private float GetRenderTime()
        {
            float time = Object.RenderTime;

            if (Object.RenderTimeframe == RenderTimeframe.Local)
                time += Runner.DeltaTime;

            return time;
        }
        
        private void RenderProjectile(
            int index,
            in ProjectileData projectile,
            float time,
            float deltaTime)
        {
            ref ProjectileView view = ref _views[index];

            if (projectile.State == ProjectileState.Empty)
            {
                Release(ref view);
                return;
            }

            int fireTick = projectile.FireTick.Raw;

            if (view && view.FireTick != fireTick)
                Release(ref view);

            bool hit = projectile.State == ProjectileState.Hit;
            bool impactPlayed = _playedFireTicks[index] >= fireTick;
            
            if (!view && hit && impactPlayed)
                return;
            
            float age = time - fireTick * deltaTime;
            float endTime = projectile.EndTick.Raw * deltaTime;

            if (hit && time >= endTime)
            {
                if (!impactPlayed)
                {
                    if (!view)
                        view = CreateView(fireTick, 0f);
                    
                    _playedFireTicks[index] = fireTick;
                    view.PlayImpact(in projectile);
                }
                else if (view)
                {
                    view.Hide();
                }

                if (age >= _lifetime)
                    Release(ref view);

                return;
            }

            if (age >= _lifetime)
            {
                Release(ref view);
                return;
            }

            if (age < 0f)
            {
                if (view)
                    view.Hide();

                return;
            }

            if (!view)
                view = CreateView(fireTick, age);

            float duration = hit
                ? Mathf.Min(
                    _lifetime,
                    (projectile.EndTick.Raw - fireTick) * deltaTime)
                : _lifetime;

            view.Draw(in projectile, _config, age, duration);
        }
        
        private ProjectileView CreateView(int fireTick, float firstAge)
        {
            ProjectileView view = Instantiate(_prefab);

            view.Initialize(fireTick, firstAge);

            return view;
        }

        private static void Release(ref ProjectileView view)
        {
            if (!view)
                return;

            Destroy(view.gameObject);

            view = null;
        }
    }
}