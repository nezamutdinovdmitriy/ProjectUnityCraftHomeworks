using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class MoneyStorageView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _amount;

        public void SetAmount(string amount) => _amount.text = amount;
    }
}