using System;

namespace MinecraftStrongholdLevelFix;

public sealed class MinecartSpawnIdentity : IEquatable<MinecartSpawnIdentity>
{
	public int XMillimeters { get; }

	public int YMillimeters { get; }

	public int ZMillimeters { get; }

	public int Occurrence { get; }

	private MinecartSpawnIdentity(int xMillimeters, int yMillimeters, int zMillimeters, int occurrence)
	{
		XMillimeters = xMillimeters;
		YMillimeters = yMillimeters;
		ZMillimeters = zMillimeters;
		Occurrence = occurrence;
	}

	public static MinecartSpawnIdentity FromPosition(float x, float y, float z, int occurrence)
	{
		return new MinecartSpawnIdentity(ToMillimeters(x), ToMillimeters(y), ToMillimeters(z), occurrence);
	}

	public bool Equals(MinecartSpawnIdentity? other)
	{
		if (other != null && XMillimeters == other.XMillimeters && YMillimeters == other.YMillimeters && ZMillimeters == other.ZMillimeters)
		{
			return Occurrence == other.Occurrence;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		return Equals(obj as MinecartSpawnIdentity);
	}

	public override int GetHashCode()
	{
		int num = 17;
		num = num * 31 + XMillimeters;
		num = num * 31 + YMillimeters;
		num = num * 31 + ZMillimeters;
		return num * 31 + Occurrence;
	}

	public override string ToString()
	{
		return $"({(float)XMillimeters / 1000f:F3}, {(float)YMillimeters / 1000f:F3}, {(float)ZMillimeters / 1000f:F3}) #{Occurrence}";
	}

	public static bool operator ==(MinecartSpawnIdentity? left, MinecartSpawnIdentity? right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(MinecartSpawnIdentity? left, MinecartSpawnIdentity? right)
	{
		return !object.Equals(left, right);
	}

	private static int ToMillimeters(float coordinate)
	{
		return (int)Math.Round(coordinate * 1000f, MidpointRounding.AwayFromZero);
	}
}
