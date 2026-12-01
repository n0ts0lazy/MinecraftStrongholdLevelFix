using System.Collections.Generic;

namespace MinecraftStrongholdLevelFix;

public sealed class MinecartSpawnPolicy
{
	private readonly HashSet<MinecartSpawnIdentity> claimed = new HashSet<MinecartSpawnIdentity>();

	public bool TryClaim(MinecartSpawnIdentity identity, bool isHost)
	{
		if (isHost)
		{
			return claimed.Add(identity);
		}
		return false;
	}

	public void ResetForLevelLoad()
	{
		claimed.Clear();
	}
}
