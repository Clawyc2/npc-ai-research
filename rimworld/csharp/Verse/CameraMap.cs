using RimWorld;
using UnityEngine;

namespace Verse;

public class CameraMap : MonoBehaviour
{
	private const float MaxDeltaTime = 0.025f;

	private const float ScreenEdgeWidth = 20f;

	private const float MapEdgeMargin = -2f;

	private const float StartingSize = 24f;

	private const float MinSize = 11f;

	private const float MaxSize = 60f;

	private const float ZoomSpeed = 2.6f;

	private const float ZoomTightness = 0.4f;

	private const float ZoomScaleFromAltDenominator = 35f;

	private const float PageKeyZoomRate = 4f;

	private const float ScrollWheelZoomRate = 0.35f;

	private const float MinAltitude = 15f;

	private const float MaxAltitude = 65f;

	private const float ReverbDummyAltitude = 65f;

	public CameraShaker shaker;

	public CameraMapConfig config = new CameraMapConfig_Normal();

	private GameObject reverbDummy;

	private Vector3 camVelocity;

	private Vector3 camRootPos;

	private float camRootSize;

	private float desiredSize;

	private Vector2 mouseDragVect = Vector2.zero;

	private Vector2 dollyVect = Vector2.zero;

	private static int lastViewRectGetFrame = -1;

	private static IntRect lastViewRect;

	public CameraZoomRange CurrentZoom
	{
		get
		{
			if (camRootSize < 12f)
			{
				return CameraZoomRange.Closest;
			}
			if (camRootSize < 13.8f)
			{
				return CameraZoomRange.Close;
			}
			if (camRootSize < 42f)
			{
				return CameraZoomRange.Middle;
			}
			if (camRootSize < 57f)
			{
				return CameraZoomRange.Far;
			}
			return CameraZoomRange.Furthest;
		}
	}

	public IntVec3 MapPosition
	{
		get
		{
			IntVec3 result = base.transform.position.ToIntVec3();
			result.y = 0;
			return result;
		}
	}

	public IntRect CurrentViewRect
	{
		get
		{
			if (Time.frameCount != lastViewRectGetFrame)
			{
				lastViewRect = default(IntRect);
				lastViewRect.minX = Mathf.FloorToInt(base.transform.position.x - base.camera.orthographicSize * base.camera.aspect - 1f);
				lastViewRect.maxX = Mathf.CeilToInt(base.transform.position.x + base.camera.orthographicSize * base.camera.aspect);
				lastViewRect.minZ = Mathf.FloorToInt(base.transform.position.z - base.camera.orthographicSize - 1f);
				lastViewRect.maxZ = Mathf.CeilToInt(base.transform.position.z + base.camera.orthographicSize);
				lastViewRectGetFrame = Time.frameCount;
			}
			return lastViewRect;
		}
	}

	private float HitchReduceFactor
	{
		get
		{
			float result = 1f;
			if (Time.deltaTime > 0.025f)
			{
				result = 0.025f / Time.deltaTime;
			}
			return result;
		}
	}

	private Vector2 CurInputDollyVect
	{
		get
		{
			Vector2 result = dollyVect;
			if (Screen.fullScreen && Prefs.EdgeScreenScroll)
			{
				Vector2 vector = Input.mousePosition;
				Vector2 point = vector;
				point.y = (float)Screen.height - point.y;
				Rect rect = new Rect(0f, 0f, 200f, 200f);
				Rect rect2 = new Rect(Screen.width - 250, 0f, 255f, 255f);
				Rect rect3 = new Rect(0f, Screen.height - 250, 205f, 255f);
				Rect rect4 = new Rect(Screen.width - 250, Screen.height - 250, 255f, 255f);
				if (Find.UIMapRoot.mainTabsRoot.openTab is TabInspect && Find.TabInspect.inspectPane.CurDrawHeight > rect3.height)
				{
					rect3.yMin = (float)Screen.height - Find.TabInspect.inspectPane.CurDrawHeight;
				}
				if (!rect.Contains(point) && !rect3.Contains(point) && !rect2.Contains(point) && !rect4.Contains(point))
				{
					Vector2 vector2 = new Vector2(0f, 0f);
					if (vector.x >= 0f && vector.x < 20f)
					{
						vector2.x -= config.dollyRateScreenEdge;
					}
					if (vector.x <= (float)Screen.width && vector.x > (float)Screen.width - 20f && vector.y < (float)(Screen.height - 200))
					{
						vector2.x += config.dollyRateScreenEdge;
					}
					if (vector.y <= (float)Screen.height && vector.y > (float)Screen.height - 20f)
					{
						vector2.y += config.dollyRateScreenEdge;
					}
					if (vector.y >= 0f && vector.y < 20f && vector.x > 300f)
					{
						vector2.y -= config.dollyRateScreenEdge;
					}
					result += vector2;
				}
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				result *= 2.4f;
			}
			return result;
		}
	}

	private void Awake()
	{
		shaker = new CameraShaker();
		reverbDummy = GameObject.Find("ReverbZoneDummy");
		ResetSize();
	}

	private void OnPreCull()
	{
		Find.WeatherManager.DrawAllWeather();
	}

	public void ResetSize()
	{
		desiredSize = 24f;
		camRootSize = desiredSize;
		base.camera.orthographicSize = desiredSize;
	}

	public void Expose()
	{
		Scribe.EnterNode("cameraMap");
		Scribe_Values.LookValue(ref camRootPos, "camRootPos");
		Scribe_Values.LookValue(ref desiredSize, "desiredSize", 0f);
		camRootSize = desiredSize;
		base.camera.orthographicSize = desiredSize;
		Scribe.ExitNode();
	}

	private void OnGUI()
	{
		if (Event.current.type == EventType.MouseDrag && Event.current.button == 2)
		{
			mouseDragVect = Event.current.delta;
			Event.current.Use();
		}
		float num = 0f;
		if (Event.current.type == EventType.ScrollWheel)
		{
			num -= Event.current.delta.y * 0.35f;
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.CameraZoom, KnowledgeAmount.TinyInteraction);
		}
		if (Event.current.type == EventType.KeyDown)
		{
			if (Event.current.keyCode == KeyBinds.mapZoomInA || Event.current.keyCode == KeyBinds.mapZoomInB)
			{
				num -= 4f;
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.CameraZoom, KnowledgeAmount.SmallInteraction);
			}
			if (Event.current.keyCode == KeyBinds.mapZoomOutA || Event.current.keyCode == KeyBinds.mapZoomOutB)
			{
				num += 4f;
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.CameraZoom, KnowledgeAmount.SmallInteraction);
			}
		}
		desiredSize -= num * 2.6f * camRootSize / 35f;
		if (desiredSize < 11f)
		{
			desiredSize = 11f;
		}
		if (desiredSize > 60f)
		{
			desiredSize = 60f;
		}
		dollyVect = Vector3.zero;
		if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
		{
			dollyVect.x = 0f - config.dollyRateKeys;
		}
		if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
		{
			dollyVect.x = config.dollyRateKeys;
		}
		if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
		{
			dollyVect.y = config.dollyRateKeys;
		}
		if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
		{
			dollyVect.y = 0f - config.dollyRateKeys;
		}
		if (mouseDragVect != Vector2.zero)
		{
			mouseDragVect *= HitchReduceFactor;
			mouseDragVect.x *= -1f;
			dollyVect += mouseDragVect * config.dollyRateMouseDrag;
			mouseDragVect = Vector2.zero;
		}
	}

	private void Update()
	{
		Vector2 curInputDollyVect = CurInputDollyVect;
		if (curInputDollyVect != Vector2.zero)
		{
			float num = (camRootSize - 11f) / 49f * 0.7f + 0.3f;
			camVelocity = new Vector3(curInputDollyVect.x, 0f, curInputDollyVect.y) * num;
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.CameraDolly, KnowledgeAmount.FrameInteraction);
		}
		if (!Find.UIRoot.layers.PreventCameraMotion)
		{
			float num2 = Time.deltaTime * HitchReduceFactor;
			camRootPos += camVelocity * num2 * config.moveSpeedScale;
			if (camRootPos.x > (float)Find.Map.Size.x + -2f)
			{
				camRootPos.x = (float)Find.Map.Size.x + -2f;
			}
			if (camRootPos.z > (float)Find.Map.Size.z + -2f)
			{
				camRootPos.z = (float)Find.Map.Size.z + -2f;
			}
			if (camRootPos.x < 2f)
			{
				camRootPos.x = 2f;
			}
			if (camRootPos.z < 2f)
			{
				camRootPos.z = 2f;
			}
		}
		if (camVelocity != Vector3.zero)
		{
			camVelocity *= config.camSpeedDecayFactor;
			if (camVelocity.magnitude < 0.1f)
			{
				camVelocity = Vector3.zero;
			}
		}
		float num3 = desiredSize - camRootSize;
		camRootSize += num3 * 0.4f;
		base.camera.orthographicSize = camRootSize;
		camRootPos.y = 15f + (camRootSize - 11f) / 49f * 50f;
		shaker.Update();
		base.transform.position = camRootPos + shaker.ShakeOffset;
		Vector3 position = base.transform.position;
		position.y = 65f;
		reverbDummy.transform.position = position;
	}

	public void JumpTo(Vector3 newLookAt)
	{
		camRootPos = new Vector3(newLookAt.x, camRootPos.y, newLookAt.z);
	}

	public void JumpTo(IntVec3 IntLoc)
	{
		JumpTo(IntLoc.ToVector3Shifted());
	}

	public float SquareSize()
	{
		return (float)Screen.height / (base.camera.orthographicSize * 2f);
	}

	public Vector2 InvertedWorldToScreenPoint(Vector3 worldLoc)
	{
		Vector3 vector = base.camera.WorldToScreenPoint(worldLoc);
		vector.y = (float)Screen.height - vector.y;
		return new Vector2(vector.x, vector.y);
	}
}
