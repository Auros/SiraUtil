using IPA.Utilities.Async;
using System;
using UnityEngine.InputSystem;
using Zenject;

namespace SiraUtil.Tools.SongControl
{
    internal class SongControlManager : IInitializable, IDisposable
    {
        private readonly ISongControl _songControl;
        private readonly SongControlOptions _songControlOptions;

        private readonly InputActionMap _inputActions;
        private readonly InputAction _quitAction;
        private readonly InputAction _restartAction;
        private readonly InputAction _pauseAction;

        public SongControlManager(ISongControl songControl, SongControlOptions songControlOptions)
        {
            _songControl = songControl;
            _songControlOptions = songControlOptions;

            _inputActions = new InputActionMap(nameof(SongControlManager));
            _quitAction = _inputActions.AddAction("Quit", InputActionType.Button, "<Keyboard>/Escape");
            _restartAction = _inputActions.AddAction("Restart", InputActionType.Button, "<Keyboard>/F4");
            _pauseAction = _inputActions.AddAction("Pause", InputActionType.Button, "<Keyboard>/F2");
        }

        public void Initialize()
        {
            _quitAction.performed += OnQuitActionPerformed;
            _restartAction.performed += OnRestartActionPerformed;
            _pauseAction.performed += OnPauseActionPerformed;

            _songControlOptions.Updated += OnSongControlOptionsChanged;

            OnSongControlOptionsChanged(_songControlOptions);

            _inputActions.Enable();
        }

        public void Dispose()
        {
            _quitAction.performed -= OnQuitActionPerformed;
            _restartAction.performed -= OnRestartActionPerformed;
            _pauseAction.performed -= OnPauseActionPerformed;

            _songControlOptions.Updated -= OnSongControlOptionsChanged;

            _inputActions.Disable();
            _inputActions.Dispose();
        }

        private void OnQuitActionPerformed(InputAction.CallbackContext context)
        {
            _songControl.Quit();
        }

        private void OnRestartActionPerformed(InputAction.CallbackContext context)
        {
            _songControl.Restart();
        }

        private void OnPauseActionPerformed(InputAction.CallbackContext context)
        {
            if (_songControl.IsPaused)
            {
                _songControl.Continue();
            }
            else
            {
                _songControl.Pause();
            }
        }

        private void OnSongControlOptionsChanged(SongControlOptions songControlOptions)
        {
            UnityMainThreadTaskScheduler.Factory.StartNew(() =>
            {
                _quitAction.ApplyBindingOverride($"<Keyboard>/{songControlOptions.ExitKeyCode}");
                _restartAction.ApplyBindingOverride($"<Keyboard>/{songControlOptions.RestartKeyCode}");
                _pauseAction.ApplyBindingOverride($"<Keyboard>/{songControlOptions.PauseToggleKeyCode}");
            });
        }
    }
}