using System;
using Game.Money;
using VContainer.Unity;

namespace Game.UI
{
    public class MoneyStoragePresenter : IInitializable, IDisposable
    {
        private readonly MoneyStorage _model;
        private readonly MoneyStorageView _view;

        public MoneyStoragePresenter(MoneyStorage model, MoneyStorageView view)
        {
            _model = model;
            _view = view;
        }

        public void Initialize()
        {
            _model.BalanceChanged += OnBalanceChanged;
            
            if(_model.StateBufferIsValid)
                OnBalanceChanged(_model.Balance);
        }

        public void Dispose() => _model.BalanceChanged -= OnBalanceChanged;

        private void OnBalanceChanged(int balance) => _view.SetAmount(balance.ToString());
    }
}