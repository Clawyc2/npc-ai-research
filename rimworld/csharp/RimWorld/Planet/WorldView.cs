using UnityEngine;
using Verse;

namespace RimWorld.Planet;

public class WorldView
{
	private const float WorldRectWidthMin = 50f;

	public Rect screenRect;

	public Vector2 worldRectCenter;

	public float worldRectWidth;

	public float ViewedWorldXMax => worldRectCenter.x + worldRectWidth / 2f;

	public float ViewedWorldXMin => worldRectCenter.x - worldRectWidth / 2f;

	public float ViewedWorldZMax => worldRectCenter.y + WorldRectHeight / 2f;

	public float ViewedWorldZMin => worldRectCenter.y - WorldRectHeight / 2f;

	public float PixelsPerWorldSquare => screenRect.width / worldRectWidth;

	public float WorldRectHeight
	{
		get
		{
			return worldRectWidth * (screenRect.height / screenRect.width);
		}
		set
		{
			worldRectWidth = value * (screenRect.width / screenRect.height);
		}
	}

	public Rect NormalizedTexViewCoords
	{
		get
		{
			Rect result = default(Rect);
			result.width = worldRectWidth / (float)WorldSize.x;
			result.height = screenRect.height / screenRect.width * result.width;
			float num = result.width / worldRectWidth;
			Vector2 vector = worldRectCenter * num;
			result.x = vector.x - worldRectWidth / 2f * num;
			result.y = vector.y - WorldRectHeight / 2f * num;
			return result;
		}
	}

	private IntVec2 WorldSize => Find.World.Size;

	private Vector2 WholeWorldScreenSize => new Vector2((float)WorldSize.x * PixelsPerWorldSquare, (float)WorldSize.z * PixelsPerWorldSquare);

	public WorldView(Rect outRect, Vector2 viewCenter, float viewWidth)
	{
		screenRect = outRect;
		worldRectCenter = viewCenter;
		worldRectWidth = viewWidth;
		ClampViewIntoWorldBounds();
	}

	public Vector2 ScreenLocOf(IntVec2 worldSquare)
	{
		float num = worldSquare.x;
		float num2 = worldSquare.z;
		num -= ViewedWorldXMin;
		num2 -= ViewedWorldZMin;
		num *= PixelsPerWorldSquare;
		num2 *= PixelsPerWorldSquare;
		num2 = screenRect.height - num2;
		num += screenRect.x;
		num2 += screenRect.y;
		num += PixelsPerWorldSquare * 0.5f;
		num2 -= PixelsPerWorldSquare * 0.5f;
		return new Vector2(num, num2);
	}

	public IntVec2 WorldSquareAt(Vector2 screenLoc)
	{
		float x = screenLoc.x;
		float y = screenLoc.y;
		x -= screenRect.x;
		y -= screenRect.y;
		y = screenRect.height - y;
		x /= PixelsPerWorldSquare;
		y /= PixelsPerWorldSquare;
		x += ViewedWorldXMin;
		y += ViewedWorldZMin;
		return new IntVec2(Mathf.FloorToInt(x), Mathf.FloorToInt(y));
	}

	public void TryDolly(Vector2 offset)
	{
		offset.x *= -1f;
		worldRectCenter += offset;
		ClampViewIntoWorldBounds();
	}

	public void TryZoom(float amount)
	{
		worldRectWidth += amount;
		ClampViewIntoWorldBounds();
	}

	private void ClampViewIntoWorldBounds()
	{
		if (worldRectWidth < 50f)
		{
			worldRectWidth = 50f;
		}
		if (worldRectWidth > (float)WorldSize.x)
		{
			worldRectWidth = WorldSize.x;
		}
		if (WorldRectHeight > (float)WorldSize.z)
		{
			WorldRectHeight = WorldSize.z;
		}
		float num = ViewedWorldXMax - (float)WorldSize.x;
		if (num > 0f)
		{
			worldRectCenter.x -= num;
		}
		float num2 = 0f - ViewedWorldXMin;
		if (num2 > 0f)
		{
			worldRectCenter.x += num2;
		}
		float num3 = ViewedWorldZMax - (float)WorldSize.z;
		if (num3 > 0f)
		{
			worldRectCenter.y -= num3;
		}
		float num4 = 0f - ViewedWorldZMin;
		if (num4 > 0f)
		{
			worldRectCenter.y += num4;
		}
	}
}
