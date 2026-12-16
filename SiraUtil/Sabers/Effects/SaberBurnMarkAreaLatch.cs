using HarmonyLib;
using SiraUtil.Affinity;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SiraUtil.Sabers.Effects
{
    internal class SaberBurnMarkAreaLatch : IDisposable, IAffinity
    {
        private SaberBurnMarkArea? _saberBurnMarkArea;
        private readonly SiraSaberFactory _siraSaberFactory;
        private readonly SaberModelManager _saberModelManager;
        private readonly Queue<SiraSaber> _earlySabers = new();

        public SaberBurnMarkAreaLatch(SiraSaberFactory siraSaberFactory, SaberModelManager saberModelManager)
        {
            _siraSaberFactory = siraSaberFactory;
            _saberModelManager = saberModelManager;
            _siraSaberFactory.SaberCreated += SiraSaberFactory_SaberCreated;
            _saberModelManager.ColorUpdated += ColorUpdated;
            _siraSaberFactory.ColorUpdated += ColorUpdated;
        }

        private void SiraSaberFactory_SaberCreated(SiraSaber siraSaber)
        {
            if (_saberBurnMarkArea == null)
            {
                _earlySabers.Enqueue(siraSaber);
            }
            else
            {
                AddSaber(siraSaber.Saber);
            }
        }

        private void ColorUpdated(Saber saber, Color color)
        {
            if (_saberBurnMarkArea == null)
            {
                return;
            }

            int index = _saberBurnMarkArea._sabers.IndexOf(saber);

            if (index == -1)
            {
                return;
            }

            Color.RGBToHSV(color.ColorWithAlpha(1f), out float h, out float s, out float _);
            color = Color.HSVToRGB(h, s, 1f);
            _saberBurnMarkArea._saberColors[index] = color;
        }

        public void Dispose()
        {
            _siraSaberFactory.ColorUpdated -= ColorUpdated;
            _saberModelManager.ColorUpdated -= ColorUpdated;
            _siraSaberFactory.SaberCreated -= SiraSaberFactory_SaberCreated;
        }

        private void AddSaber(Saber saber)
        {
            if (_saberBurnMarkArea == null)
            {
                return;
            }

            _saberBurnMarkArea._sabers = _saberBurnMarkArea._sabers.AddToArray(saber);
            _saberBurnMarkArea._saberColors = _saberBurnMarkArea._saberColors.AddToArray(_saberModelManager.GetPhysicalSaberColor(saber));
            _saberBurnMarkArea._prevBurnMarkPos = _saberBurnMarkArea._prevBurnMarkPos.AddToArray(default);
            _saberBurnMarkArea._prevBurnMarkPosValid = _saberBurnMarkArea._prevBurnMarkPosValid.AddToArray(default);
        }

        [AffinityPostfix]
        [AffinityPatch(typeof(SaberBurnMarkArea), nameof(SaberBurnMarkArea.Initialize))]
        internal void BurnAreaStarting(SaberBurnMarkArea __instance)
        {
            _saberBurnMarkArea = __instance;
            // TODO: This allocates a new array on every iteration. This could be more efficient.
            foreach (SiraSaber siraSaber in _earlySabers)
            {
                AddSaber(siraSaber.Saber);
            }

            _earlySabers.Clear();
        }
    }
}