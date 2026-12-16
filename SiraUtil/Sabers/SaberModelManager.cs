using SiraUtil.Extras;
using SiraUtil.Logging;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace SiraUtil.Sabers
{
    /// <summary>
    /// Manages sabers and their models
    /// </summary>
    public class SaberModelManager : ILateTickable, IDisposable
    {
        private readonly SiraLog _siraLog;
        private readonly ColorManager _colorManager;
        private readonly SiraSaberFactory _siraSaberFactory;
        private readonly Dictionary<Saber, SiraSaber> _siraSaberLink = [];
        private readonly Dictionary<Saber, SaberModelController> _saberModelLink = [];
        private readonly Dictionary<Saber, Color> _pendingColors = [];
        private readonly List<Saber> _sabersToRetry = [];
        private readonly Queue<(Saber saber, SaberModelController saberModelController, Color color)> _colorUpdateQueue = [];

        /// <summary>
        /// Called when a saber's color has been changed.
        /// </summary>
        public event Action<Saber, Color>? ColorUpdated;

        internal SaberModelManager(SiraLog siraLog, ColorManager colorManager, SiraSaberFactory siraSaberFactory)
        {
            _siraLog = siraLog;
            _colorManager = colorManager;
            _siraSaberFactory = siraSaberFactory;
            _siraSaberFactory.SaberCreated += SiraSaberFactory_SaberCreated;
        }

        /// <summary>
        /// Gets the saber model controller associated with a Saber, or null if it can't be found.
        /// </summary>
        /// <param name="saber">The saber to get the model for.</param>
        /// <returns>The model controller of the saber, or null if it can't be found.</returns>
        public SaberModelController? GetSaberModelController(Saber saber)
        {
            if (_saberModelLink.TryGetValue(saber, out SaberModelController saberModelController))
            {
                return saberModelController;
            }

            Transform transform = saber.transform;

            for (int i = 0; i < transform.childCount; i++)
            {
                if (transform.GetChild(i).TryGetComponent(out saberModelController))
                {
                    _siraLog.Debug("Adding model to cache, establishing a link.");
                    _saberModelLink.Add(saber, saberModelController);
                    return saberModelController;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the color of a saber.
        /// </summary>
        /// <param name="saber">The saber to get the color of.</param>
        /// <returns>The color of the saber, or the color of the saber type if the saber's physical color can't be found.</returns>
        public Color GetPhysicalSaberColor(Saber saber)
        {
            SaberModelController? saberModelController = GetSaberModelController(saber);

            if (saberModelController != null)
            {
                Color color = saberModelController.GetColor();
                return color;
            }

            return _colorManager.ColorForSaberType(saber.saberType);
        }

        /// <summary>
        /// Efficiently changes the color of a saber.
        /// </summary>
        /// <param name="saber">The saber to change the color of.</param>
        /// <param name="color">The color to change the saber to.</param>
        public void SetColor(Saber saber, Color color)
        {
            if (TrySetColor(saber, color))
            {
                _pendingColors.Remove(saber);
                return;
            }

            if (!_pendingColors.ContainsKey(saber))
            {
                _siraLog.Debug("Could not find saber model controller. Color will be applied once it exists.");
            }

            _pendingColors[saber] = color;
        }

        /// <summary>
        /// Object tick loop.
        /// </summary>
        /// <remarks>
        /// This is called by Zenject. Please don't call it manually.
        /// </remarks>
        public void LateTick()
        {
            while (_colorUpdateQueue.Count > 0)
            {
                (Saber saber, SaberModelController saberModelController, Color color) = _colorUpdateQueue.Dequeue();
                _siraLog.Debug("Updated color of saber.");
                saberModelController.SetColor(color);
                ColorUpdated?.Invoke(saber, color);
            }

            if (_pendingColors.Count == 0)
            {
                return;
            }

            _sabersToRetry.Clear();

            foreach (Saber saber in _pendingColors.Keys)
            {
                _sabersToRetry.Add(saber);
            }

            foreach (Saber saber in _sabersToRetry)
            {
                if (saber == null || (_pendingColors.TryGetValue(saber, out Color color) && TrySetColor(saber, color)))
                {
                    _pendingColors.Remove(saber!);
                }
            }
        }

        /// <summary>
        /// Disposes this object.
        /// </summary>
        /// <remarks>
        /// This is called by Zenject. Please don't call it manually.
        /// </remarks>
        public void Dispose()
        {
            _siraSaberFactory.SaberCreated -= SiraSaberFactory_SaberCreated;
        }

        private void SiraSaberFactory_SaberCreated(SiraSaber siraSaber)
        {
            _siraSaberLink.Add(siraSaber.Saber, siraSaber);
            _saberModelLink.Add(siraSaber.Saber, siraSaber.Model);
        }

        private bool TrySetColor(Saber saber, Color color)
        {
            if (_siraSaberLink.TryGetValue(saber, out SiraSaber siraSaber))
            {
                siraSaber.SetColor(color);
                return true;
            }

            SaberModelController? saberModelController = GetSaberModelController(saber);
            if (saberModelController == null)
            {
                return false;
            }

            _siraLog.Debug("Enqueing color update.");
            _colorUpdateQueue.Enqueue((saber, saberModelController, color));

            return true;
        }
    }
}