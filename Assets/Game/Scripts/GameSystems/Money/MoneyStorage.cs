using System;
using Fusion;
using Sirenix.OdinInspector;

namespace Game.Money
{
    public class MoneyStorage : NetworkBehaviour
    {
        public event Action<int> BalanceChanged;

        [Networked, OnChangedRender(nameof(OnBalanceChanged))]
        public int Balance { get; private set; }

        public override void Spawned()
        {
            base.Spawned();
            
            OnBalanceChanged();
        }

        [Button]
        public void Add(int amount)
        {
            if (!HasStateAuthority || amount <= 0)
                return;

            Balance += amount;
        }

        [Button]
        public bool TrySpend(int amount)
        {
            if (!HasStateAuthority || amount <= 0 || Balance < amount)
                return false;

            Balance -= amount;
            return true;
        }

        private void OnBalanceChanged() => BalanceChanged?.Invoke(Balance);
    }
}