using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity;

public class PointAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private Color _color = Color.green;

	[SerializeField]
	private float _radius = 15f;

	private void OnEnable()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ApplyColor(_color);
		ApplyRadius(_radius);
	}

	private void OnDisable()
	{
		ApplyRadius(0f);
	}

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(_color);
	}

	public void SetRadius(float radius)
	{
		_radius = radius;
		ApplyRadius(_radius);
	}

	public void Draw(Vector3 position)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SetActive(isActive: true);
		((Component)this).transform.localPosition = position;
	}

	public void Draw(Landmark target, Vector3 scale, bool visualizeZ = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			Vector3 point = GetScreenRect().GetPoint(target, scale, rotationAngle, isMirrored);
			if (!visualizeZ)
			{
				point.z = 0f;
			}
			((Component)this).transform.localPosition = point;
		}
	}

	public void Draw(NormalizedLandmark target, bool visualizeZ = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			Vector3 point = GetScreenRect().GetPoint(target, rotationAngle, isMirrored);
			if (!visualizeZ)
			{
				point.z = 0f;
			}
			((Component)this).transform.localPosition = point;
		}
	}

	public void Draw(LocationData.Types.RelativeKeypoint target, float threshold = 0f)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			Draw(Vector2.op_Implicit(GetScreenRect().GetPoint(target, rotationAngle, isMirrored)));
			SetColor(GetColor(target.Score, threshold));
		}
	}

	private void ApplyColor(Color color)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).GetComponent<Renderer>().material.color = color;
	}

	private void ApplyRadius(float radius)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = radius * Vector3.one;
	}

	private Color GetColor(float score, float threshold)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		float num = (score - threshold) / (1f - threshold);
		return Color.HSVToRGB(Mathf.Lerp(90f, 0f, num) / 360f, 1f, 1f);
	}
}
