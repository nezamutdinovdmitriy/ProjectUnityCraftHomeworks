using System;
using App;
using Cysharp.Threading.Tasks;
using Fusion;
using UnityEngine;
using VContainer.Unity;

namespace Menu
{
    public class MenuPresenter : IInitializable, IDisposable
    {
        private readonly MenuView _view;
        private readonly GameSessionClient _sessionClient;
        
        public MenuPresenter(MenuView view, GameSessionClient sessionClient)
        {
            _view = view; 
            _sessionClient = sessionClient;
        }

        public void Initialize() => _view.PlayButtonClicked += OnPlayButtonClicked;
        public void Dispose() => _view.PlayButtonClicked -= OnPlayButtonClicked;

        private async void OnPlayButtonClicked()
        {
            _view.SetPlayButtonInteractable(false);
            
            StartGameResult result = await _sessionClient.StartGameAsync();

            if (result?.Ok == true)
                return;
            
            if(result != null)
                Debug.LogError(result);

            if (_view)
                _view.SetPlayButtonInteractable(true);
        }
    }
}