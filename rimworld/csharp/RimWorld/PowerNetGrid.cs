using Verse;

namespace RimWorld;

public static class PowerNetGrid
{
	private static PowerNet[] netGrid;

	public static void Reinit()
	{
		netGrid = new PowerNet[CellIndices.NumGridCells];
	}

	public static PowerNet TransmittedPowerNetAt(IntVec3 c)
	{
		return netGrid[CellIndices.CellToIndex(c)];
	}

	public static void Notify_PowerNetCreated(PowerNet newNet)
	{
		foreach (CompPower transmitter in newNet.transmitters)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(transmitter.parent))
			{
				netGrid[CellIndices.CellToIndex(item)] = newNet;
			}
		}
	}

	public static void Notify_PowerNetDeleted(PowerNet deadNet)
	{
		foreach (CompPower transmitter in deadNet.transmitters)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(transmitter.parent))
			{
				netGrid[CellIndices.CellToIndex(item)] = null;
			}
		}
	}
}
