using System;
using Game.Components;
using SampleGame;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Game.View.Presenters
{
    [DisallowMultipleComponent]
    public sealed class UnitCardsPresenter : MonoBehaviour
    {
        [SerializeField] private UnitCardView _cardPrefab;
        [SerializeField] private Transform _container;

        private UnitCardPresenter[] _unitCardPresenters = Array.Empty<UnitCardPresenter>();

        private World _world;
        private EntityQuery _playerQuery;
        private EntityQuery _gameContextQuery;
        private EntityQuery _unitCatalogQuery;
        private bool _queriesCreated;

        private void Awake()
        {
            if (_cardPrefab == null || _container == null)
            {
                Debug.LogError("Assign a unit card prefab and container.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            _world = World.DefaultGameObjectInjectionWorld;

            if (_world is not {IsCreated: true})
            {
                Debug.LogError("The default ECS world is unavailable.", this);
                enabled = false;
                return;
            }

            InitializeQueries(_world.EntityManager);
            TryCreateCards();
        }

        private void OnDisable() => DisablePurchases();

        private void OnDestroy()
        {
            if (!_queriesCreated || _world is not {IsCreated: true})
                return;

            EntityManager manager = _world.EntityManager;

            if (manager.IsQueryValid(_playerQuery))
                _playerQuery.Dispose();

            if (manager.IsQueryValid(_gameContextQuery))
                _gameContextQuery.Dispose();

            if (manager.IsQueryValid(_unitCatalogQuery))
                _unitCatalogQuery.Dispose();
        }

        private void LateUpdate()
        {
            if (!_queriesCreated || _world is not {IsCreated: true})
            {
                DisablePurchases();
                return;
            }

            if (_unitCardPresenters.Length == 0 && !TryCreateCards())
                return;

            if (!TryReadState(out int energy, out bool purchasesAllowed))
            {
                DisablePurchases();
                return;
            }

            for (int itemIndex = 0;
                 itemIndex < _unitCardPresenters.Length;
                 itemIndex++)
            {
                UnitCardPresenter unitCardPresenter = _unitCardPresenters[itemIndex];
                unitCardPresenter.Refresh(energy, purchasesAllowed);

                if (unitCardPresenter.TryConsumePurchaseClick())
                    EnqueuePurchase(itemIndex);
            }
        }

        private void InitializeQueries(EntityManager entityManager)
        {
            _playerQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<Player, LocalPlayer, Energy>()
                .WithAllRW<UnitPurchaseRequest>()
                .Build(entityManager);

            _gameContextQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<GameState>()
                .Build(entityManager);

            _unitCatalogQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<UnitCatalogReference, UnitPrefab>()
                .Build(entityManager);

            _queriesCreated = true;
        }

        private bool TryReadState(out int energy, out bool purchasesAllowed)
        {
            energy = 0;
            purchasesAllowed = false;

            if (!_playerQuery.TryGetSingleton(out Energy playerEnergy) ||
                !_gameContextQuery.TryGetSingleton(out GameState state) ||
                !_unitCatalogQuery.HasSingleton<UnitCatalogReference>())
                return false;

            energy = playerEnergy.Value;
            purchasesAllowed = state.Value == GameStateType.Playing;

            return true;
        }

        private void CreateCards(UnitCardsCatalog catalog)
        {
            _unitCardPresenters = new UnitCardPresenter[catalog.Cards.Count];

            int itemIndex = 0;
            foreach (UnitCardConfig config in catalog.Cards)
            {
                UnitCardView view = Instantiate(_cardPrefab, _container);
                _unitCardPresenters[itemIndex] = new UnitCardPresenter(view, config);
                itemIndex++;
            }
        }

        private bool TryCreateCards()
        {
            if (!_unitCatalogQuery.TryGetSingleton(out UnitCatalogReference catalogReference))
                return false;

            UnitCardsCatalog catalog = catalogReference.Catalog.Value;

            if (catalog == null || catalog.Cards.Count == 0)
                return false;

            CreateCards(catalog);
            return true;
        }

        private void EnqueuePurchase(int itemIndex)
        {
            DynamicBuffer<UnitPurchaseRequest> requests = _playerQuery
                .GetSingletonBuffer<UnitPurchaseRequest>();

            requests.Add(new UnitPurchaseRequest
            {
                ItemIndex = itemIndex
            });
        }

        private void DisablePurchases()
        {
            foreach (UnitCardPresenter unitCardPresenter in _unitCardPresenters)
                unitCardPresenter.DisablePurchase();
        }
    }
}