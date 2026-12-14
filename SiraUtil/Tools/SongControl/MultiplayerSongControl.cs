using SiraUtil.Logging;
using Zenject;

namespace SiraUtil.Tools.SongControl
{
    internal class MultiplayerSongControl : ISongControl
    {
        private readonly SiraLog _logger;
        private readonly MultiplayerLocalActivePlayerInGameMenuViewController? _multiplayerLocalActivePlayerInGameMenuViewController;
        private readonly GameScenesManager _gameScenesManager;

        internal MultiplayerSongControl(SiraLog logger, [InjectOptional] MultiplayerLocalActivePlayerInGameMenuViewController multiplayerLocalActivePlayerInGameMenuViewController, GameScenesManager gameScenesManager)
        {
            _logger = logger;
            _multiplayerLocalActivePlayerInGameMenuViewController = multiplayerLocalActivePlayerInGameMenuViewController;
            _gameScenesManager = gameScenesManager;
        }

        public bool IsPaused => _multiplayerLocalActivePlayerInGameMenuViewController != null && _multiplayerLocalActivePlayerInGameMenuViewController.isActiveAndEnabled;

        public void Continue()
        {
            if (_multiplayerLocalActivePlayerInGameMenuViewController != null)
            {
                _multiplayerLocalActivePlayerInGameMenuViewController.ResumeButtonPressed();
            }
        }

        public void Pause()
        {
            if (_multiplayerLocalActivePlayerInGameMenuViewController != null)
            {
                _multiplayerLocalActivePlayerInGameMenuViewController.ShowMenu();
            }
        }

        public void Quit()
        {
            if (_gameScenesManager.isInTransition)
            {
                _logger.Warn("Cannot quit while scene is transitioning.");
                return;
            }

            if (_multiplayerLocalActivePlayerInGameMenuViewController != null)
            {
                _multiplayerLocalActivePlayerInGameMenuViewController.GiveUpButtonPressed();
            }
        }

        public void Restart()
        {
            if (_gameScenesManager.isInTransition)
            {
                _logger.Warn("Cannot restart while scene is transitioning.");
                return;
            }

            if (_multiplayerLocalActivePlayerInGameMenuViewController != null)
            {
                _multiplayerLocalActivePlayerInGameMenuViewController.GiveUpButtonPressed();
            }
        }
    }
}