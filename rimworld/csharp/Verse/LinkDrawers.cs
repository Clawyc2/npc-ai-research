using System;
using RimWorld;

namespace Verse;

public static class LinkDrawers
{
	public static LinkDrawer basic = new LinkDrawer();

	public static LinkDrawer_CornerFiller cornerFiller = new LinkDrawer_CornerFiller();

	public static LinkDrawer_Transmitter transmitter = new LinkDrawer_Transmitter();

	public static LinkDrawer_TransmitterOverlay transmitterOverlay = new LinkDrawer_TransmitterOverlay();

	public static LinkDrawer GetOfType(LinkDrawerType type)
	{
		return type switch
		{
			LinkDrawerType.None => null, 
			LinkDrawerType.Basic => basic, 
			LinkDrawerType.CornerFiller => cornerFiller, 
			LinkDrawerType.Transmitter => transmitter, 
			LinkDrawerType.TransmitterOverlay => transmitterOverlay, 
			_ => throw new ArgumentException(), 
		};
	}
}
