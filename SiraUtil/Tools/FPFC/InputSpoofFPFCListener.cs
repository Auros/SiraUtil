using SiraUtil.Affinity;

namespace SiraUtil.Tools.FPFC
{
    internal class InputSpoofFPFCListener : IAffinity
    {
        private readonly IFPFCSettings _fpfcSettings;

        private readonly DevicelessVRHelper _devicelessVRHelper = new();

        internal InputSpoofFPFCListener(IFPFCSettings fpfcSettings)
        {
            _fpfcSettings = fpfcSettings;
        }

        [AffinityPrefix]
        [AffinityPatch(typeof(UnityXRHelper), nameof(IVRPlatformHelper.GetTriggerValue))]
        protected bool GetTriggerValueOverridePatch(ref float __result)
        {
            if (_fpfcSettings.Enabled)
            {
                __result = _devicelessVRHelper.GetTriggerValue(default);
                return false;
            }

            return true;
        }
    }
}