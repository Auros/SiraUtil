using SiraUtil.Logging;

namespace SiraUtil.Tools.SongControl
{
    internal class StandardSongControl : ISongControl
    {
        private readonly SiraLog _logger;
        private readonly PauseController _pauseController;
        private readonly PauseMenuManager _pauseMenuManager;
        private readonly GameScenesManager _gameScenesManager;

        public StandardSongControl(SiraLog logger, PauseController pauseController, PauseMenuManager pauseMenuManager, GameScenesManager gameScenesManager)
        {
            _logger = logger;
            _pauseController = pauseController;
            _pauseMenuManager = pauseMenuManager;
            _gameScenesManager = gameScenesManager;
        }

        public bool IsPaused => _pauseController._paused == PauseController.PauseState.Paused;

        public void Continue()
        {
            _pauseMenuManager.ContinueButtonPressed();
        }

        public void Pause()
        {
            _pauseController.Pause();
        }

        public void Quit()
        {
            if (_gameScenesManager.isInTransition)
            {
                _logger.Warn("Cannot quit while scene is transitioning.");
                return;
            }

            _pauseMenuManager.MenuButtonPressed();
        }

        public void Restart()
        {
            if (_gameScenesManager.isInTransition)
            {
                _logger.Warn("Cannot restart while scene is transitioning.");
                return;
            }

            _pauseMenuManager.RestartButtonPressed();
        }
    }
}