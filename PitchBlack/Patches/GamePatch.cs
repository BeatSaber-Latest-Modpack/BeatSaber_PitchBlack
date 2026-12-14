using HarmonyLib;

namespace PitchBlack.Patches
{
    [HarmonyPatch(typeof(BeatmapData), nameof(BeatmapData.InsertBeatmapEventData))]

	static class SkipEvent
    {
		static bool Prefix()
		{
			if(Config.Instance.Enabled && Config.Instance.Light)
            {
				return false;
			}

			return true;
		}
	}

	// The game keeps the last map for when it's played again, with or without its events
	[HarmonyPatch(typeof(BeatmapDataLoader), nameof(BeatmapDataLoader.CreateOrGetTransformedBeatmapDataAsync))]

	static class ReloadMap
	{
		static bool wasSkipping = false;

		static void Prefix(BeatmapDataLoader __instance)
		{
			var skipping = Config.Instance.Enabled && Config.Instance.Light;
			if (skipping != wasSkipping)
			{
				__instance.ClearLastUsedBeatmapCache();
			}

			wasSkipping = skipping;
		}
	}

	[HarmonyPatch(typeof(LightSwitchEventEffect), nameof(LightSwitchEventEffect.Start))]

	static class PitchBlack
	{
		static bool Prefix()
		{
			if (Config.Instance.Enabled && Config.Instance.Light)
			{
				return false;
			}

			return true;
		}
	}


	[HarmonyPatch(typeof(StaticEnvironmentLights), nameof(StaticEnvironmentLights.Awake))]

	static class RemoveStatic
	{
		static bool Prefix()
		{
			if (Config.Instance.Enabled && Config.Instance.Light)
			{
				return false;
			}

			return true;
		}
	}

	[HarmonyPatch(typeof(Spectrogram), nameof(Spectrogram.Update))]

	static class RemoveSpectrogram
	{
		static bool Prefix()
		{
			if (Config.Instance.Enabled && Config.Instance.Spectrogram)
			{
				return false;
			}

			return true;
		}
	}
}
