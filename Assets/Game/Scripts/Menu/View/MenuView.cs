using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Menu
{
    public sealed class MenuView : MonoBehaviour
    {
        public event UnityAction PlayButtonClicked
        {
            add => _playButton.onClick.AddListener(value);
            remove => _playButton.onClick.RemoveListener(value);
        }
        
        [SerializeField] private Button _playButton;

        public void SetPlayButtonInteractable(bool interactable)
        {
            _playButton.interactable = interactable;
        }
    }
}