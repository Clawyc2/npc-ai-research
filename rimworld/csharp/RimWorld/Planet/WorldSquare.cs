namespace RimWorld.Planet;

public class WorldSquare
{
	public BiomeDef biome;

	public float elevation = 100f;

	public Hilliness hilliness;

	public float temperature = 20f;

	public float rainfall;

	public override string ToString()
	{
		return string.Concat("(", biome, " elev=", elevation, "m hill=", hilliness, " temp=", temperature, "°C rain=", rainfall, "mm)");
	}
}
