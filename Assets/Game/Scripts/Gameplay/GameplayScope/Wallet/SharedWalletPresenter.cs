using System;
using Game.UI;
using VContainer.Unity;

namespace Gameplay
{
    public class SharedWalletPresenter : IInitializable, IDisposable
    {
        private readonly SharedWallet _wallet;
        private readonly TextView _view;

        public SharedWalletPresenter(SharedWallet wallet, TextView view)
        {
            _wallet = wallet;
            _view = view;
        }

        public void Initialize()
        {
            _wallet.BalanceChanged += OnBalanceChanged;
            
            if(_wallet.StateBufferIsValid)
                OnBalanceChanged(_wallet.Balance);
        }

        public void Dispose() => _wallet.BalanceChanged -= OnBalanceChanged;

        private void OnBalanceChanged(int balance) => _view.SetAmount(balance.ToString());
    }
}