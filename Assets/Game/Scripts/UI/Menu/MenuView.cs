using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.UI
{
    public class MenuView : MonoBehaviour
    {
        public event UnityAction PlayButtonClicked
        {
            add => _playButton.onClick.AddListener(value);
            remove => _playButton.onClick.RemoveListener(value);
        }
        
        [SerializeField] private Button _playButton;
    }
}