using System;

namespace MinecraftStrongholdLevelFix;

internal static class GoldenAppleLocalization
{
	internal const string DisplayName = "Golden Apple";

	internal static bool IsAffectedPrefab(string name)
	{
		return name.StartsWith("MC Item Golden Apple", StringComparison.Ordinal);
	}
}
