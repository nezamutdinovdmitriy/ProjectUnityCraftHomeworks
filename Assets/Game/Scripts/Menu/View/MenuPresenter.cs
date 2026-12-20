using System;
using App.GameSession;
using VContainer.Unity;

namespace Menu
{
    public class MenuPresenter : IInitializable, IDisposable
    {
        private readonly MenuView _view;
        private readonly GameSessionLauncher _sessionLauncher;
        
        public MenuPresenter(MenuView view, GameSessionLauncher sessionLauncher)
        {
            _view = view; 
            _sessionLauncher = sessionLauncher;
        }

        public void Initialize() => _view.PlayButtonClicked += OnPlayButtonClicked;
        public void Dispose() => _view.PlayButtonClicked -= OnPlayButtonClicked;

        private void OnPlayButtonClicked()
        {
            _sessionLauncher.StartSession();
        }
    }
}