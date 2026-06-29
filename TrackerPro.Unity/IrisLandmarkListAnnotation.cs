using System.Collections.Generic;
using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class IrisLandmarkListAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private PointListAnnotation _landmarkListAnnotation;

	[SerializeField]
	private CircleAnnotation _circleAnnotation;

	public override bool isMirrored
	{
		set
		{
			_landmarkListAnnotation.isMirrored = value;
			_circleAnnotation.isMirrored = value;
			base.isMirrored = value;
		}
	}

	public override RotationAngle rotationAngle
	{
		set
		{
			_landmarkListAnnotation.rotationAngle = value;
			_circleAnnotation.rotationAngle = value;
			base.rotationAngle = value;
		}
	}

	public void SetLandmarkColor(Color landmarkColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_landmarkListAnnotation.SetColor(landmarkColor);
	}

	public void SetLandmarkRadius(float landmarkRadius)
	{
		_landmarkListAnnotation.SetRadius(landmarkRadius);
	}

	public void SetCircleColor(Color circleColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_circleAnnotation.SetColor(circleColor);
	}

	public void SetCircleWidth(float circleWidth)
	{
		_circleAnnotation.SetLineWidth(circleWidth);
	}

	public void Draw(IList<NormalizedLandmark> target, bool visualizeZ = false, int vertices = 128)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			_landmarkListAnnotation.Draw(target, visualizeZ);
			Rect screenRect = GetScreenRect();
			Vector3 point = screenRect.GetPoint(target[0], rotationAngle, isMirrored);
			if (!visualizeZ)
			{
				point.z = 0f;
			}
			float radius = CalculateRadius(screenRect, target);
			_circleAnnotation.Draw(point, radius, vertices);
		}
	}

	public void Draw(NormalizedLandmarkList target, bool visualizeZ = false, int vertices = 128)
	{
		Draw((IList<NormalizedLandmark>)(target?.Landmark), visualizeZ, vertices);
	}

	private float CalculateRadius(Rect rect, IList<NormalizedLandmark> target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		float num = CalculateDistance(rect, target[1], target[3]);
		float num2 = CalculateDistance(rect, target[2], target[4]);
		return (num + num2) / 4f;
	}

	private float CalculateDistance(Rect rect, NormalizedLandmark a, NormalizedLandmark b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Vector3 point = rect.GetPoint(a, rotationAngle, isMirrored);
		Vector3 point2 = rect.GetPoint(b, rotationAngle, isMirrored);
		point.z = 0f;
		point2.z = 0f;
		return Vector3.Distance(point, point2);
	}
}
