using System;
using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity;

public class RectangleAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private LineRenderer _lineRenderer;

	[SerializeField]
	private Color _color = Color.red;

	[SerializeField]
	[Range(0f, 1f)]
	private float _lineWidth = 1f;

	public float width;

	private static readonly Vector3[] _EmptyPositions = (Vector3[])(object)new Vector3[4]
	{
		Vector3.zero,
		Vector3.zero,
		Vector3.zero,
		Vector3.zero
	};

	private void OnEnable()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ApplyColor(_color);
		ApplyLineWidth(_lineWidth);
	}

	private void OnDisable()
	{
		ApplyLineWidth(0f);
		_lineRenderer.SetPositions(_EmptyPositions);
	}

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(_color);
	}

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(_lineWidth);
	}

	public void Draw(Vector3[] positions)
	{
		_lineRenderer.SetPositions(positions ?? _EmptyPositions);
	}

	public void Draw(Rect target, Vector2Int imageSize)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			Draw(GetScreenRect().GetRectVertices(target, imageSize, rotationAngle, isMirrored));
		}
	}

	public void Draw(NormalizedRect target)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			Draw(GetScreenRect().GetRectVertices(target, rotationAngle, isMirrored));
		}
	}

	public void Draw(LocationData target, Vector2Int imageSize)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			switch (target.Format)
			{
			case LocationData.Types.Format.BoundingBox:
				Draw(GetScreenRect().GetRectVertices(target.BoundingBox, imageSize, rotationAngle, isMirrored));
				break;
			case LocationData.Types.Format.RelativeBoundingBox:
				Draw(GetScreenRect().GetRectVertices(target.RelativeBoundingBox, rotationAngle, isMirrored));
				break;
			default:
				throw new ArgumentException($"The format of the LocationData must be BoundingBox or RelativeBoundingBox, but {target.Format}");
			}
		}
	}

	public void Draw(LocationData target)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			switch (target.Format)
			{
			case LocationData.Types.Format.RelativeBoundingBox:
				Draw(GetScreenRect().GetRectVertices(target.RelativeBoundingBox, rotationAngle, isMirrored));
				break;
			default:
				throw new ArgumentException($"The format of the LocationData must be RelativeBoundingBox, but {target.Format}");
			}
		}
	}

	private void ApplyColor(Color color)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_lineRenderer != (Object)null)
		{
			_lineRenderer.startColor = color;
			_lineRenderer.endColor = color;
		}
	}

	private void ApplyLineWidth(float lineWidth)
	{
		if ((Object)(object)_lineRenderer != (Object)null)
		{
			_lineRenderer.startWidth = lineWidth;
			_lineRenderer.endWidth = lineWidth;
		}
	}
}
