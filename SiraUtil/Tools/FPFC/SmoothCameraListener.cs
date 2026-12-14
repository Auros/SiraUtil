using JetBrains.Annotations;
using SiraUtil.Affinity;
using System.ComponentModel;
using UnityEngine;
using Zenject;

namespace SiraUtil.Tools.FPFC
{
    internal class SmoothCameraListener : MonoBehaviour, IAffinity
    {
        private IFPFCSettings? _fpfcSettings;
        private SmoothCameraController _smoothCameraController = null!;

        [Inject]
        [UsedImplicitly]
        private void Construct(IFPFCSettings fpfcSettings, SmoothCameraController smoothCameraController)
        {
            _fpfcSettings = fpfcSettings;
            _smoothCameraController = smoothCameraController;
        }

        protected void OnEnable()
        {
            if (_fpfcSettings != null)
            {
                _fpfcSettings.PropertyChanged += OnFPFCSettingsPropertyChanged;
                UpdateState();
            }
        }

        protected void Start() => OnEnable();

        protected void OnDisable()
        {
            _fpfcSettings?.PropertyChanged -= OnFPFCSettingsPropertyChanged;
        }

        private void OnFPFCSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IFPFCSettings.Enabled))
            {
                UpdateState();
            }
        }

        private void UpdateState()
        {
            if (_fpfcSettings!.Enabled)
            {
                _smoothCameraController._smoothCamera.enabled = false;
            }
            else
            {
                _smoothCameraController.ActivateSmoothCameraIfNeeded();
            }
        }

        [AffinityPatch(typeof(SmoothCamera), nameof(SmoothCamera.OnDisable))]
        [AffinityPrefix]
        private void OnSmoothCameraDisable(SmoothCamera __instance)
        {
            __instance._xrDisplaySubsystem = XRSubsystemHelper.GetCurrentDisplaySubsystem();
        }
    }
}