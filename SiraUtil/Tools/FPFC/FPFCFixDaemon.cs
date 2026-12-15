using SiraUtil.Affinity;
using UnityEngine;

namespace SiraUtil.Tools.FPFC
{
    internal class FPFCFixDaemon : IAffinity
    {
        private readonly IFPFCSettings _fpfcSettings;

        public FPFCFixDaemon(IFPFCSettings fpfcSettings)
        {
            _fpfcSettings = fpfcSettings;
        }

        [AffinityPatch(typeof(UnityXRSystemState), nameof(UnityXRSystemState.UpdateUserPresence))]
        [AffinityPrefix]
        protected bool ForceUserPresence(UnityXRSystemState __instance)
        {
            if (!_fpfcSettings.Enabled)
            {
                return true;
            }

            __instance.SetUserPresence(false);
            __instance.SetInputFocus(true);

            return false;
        }

        [AffinityPatch(typeof(UnityXRHelper), nameof(UnityXRHelper.GetThumbstickValue))]
        protected void GetThumbstickValue(ref Vector2 __result)
        {
            if (_fpfcSettings.Enabled)
            {
                __result = new Vector2(Input.GetAxis("Mouse ScrollWheel"), Input.GetAxis("Mouse ScrollWheel"));
            }
        }

        [AffinityPatch(typeof(PauseController), nameof(PauseController.HadFpfcEnabledAtInit))]
        [AffinityPrefix]
        protected bool HadFpfcEnabledAtInit(ref bool __result)
        {
            __result = _fpfcSettings.Enabled;
            return false;
        }
    }
}