using System;
using App.GameSession;
using VContainer.Unity;

namespace Game.UI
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

        private void OnPlayButtonClicked()
        {
            _sessionClient.StartSession();
        }
    }
}