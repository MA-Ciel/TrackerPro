using System.Collections.Generic;
using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class DetectionAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private RectangleAnnotation _locationDataAnnotation;

	[SerializeField]
	private PointListAnnotation _relativeKeypointsAnnotation;

	[SerializeField]
	private LabelAnnotation _labelAnnotation;

	public override bool isMirrored
	{
		set
		{
			_locationDataAnnotation.isMirrored = value;
			_relativeKeypointsAnnotation.isMirrored = value;
			_labelAnnotation.isMirrored = value;
			base.isMirrored = value;
		}
	}

	public override RotationAngle rotationAngle
	{
		set
		{
			_locationDataAnnotation.rotationAngle = value;
			_relativeKeypointsAnnotation.rotationAngle = value;
			_labelAnnotation.rotationAngle = value;
			base.rotationAngle = value;
		}
	}

	public void SetLineWidth(float lineWidth)
	{
		_locationDataAnnotation.SetLineWidth(lineWidth);
	}

	public void SetKeypointRadius(float radius)
	{
		_relativeKeypointsAnnotation.SetRadius(radius);
	}

	public void Draw(Detection target, float threshold = 0f)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			float score = ((target.Score.Count > 0) ? target.Score[0] : 1f);
			Color color = GetColor(score, Mathf.Clamp(threshold, 0f, 1f));
			Vector3[] rectVertices = GetScreenRect().GetRectVertices(target.LocationData.RelativeBoundingBox, rotationAngle, isMirrored);
			_locationDataAnnotation.SetColor(GetColor(score, Mathf.Clamp(threshold, 0f, 1f)));
			_locationDataAnnotation.Draw(rectVertices);
			float num = rectVertices[2].x - rectVertices[0].x;
			float num2 = rectVertices[2].y - rectVertices[0].y;
			string text = ((target.Label.Count > 0) ? target.Label[0] : null);
			int num3 = ((int)rotationAngle / 90 + 1) % 4;
			float maxHeight;
			float maxWidth;
			if (!ImageCoordinate.IsInverted(rotationAngle))
			{
				float num4 = num2;
				maxHeight = num4;
				maxWidth = num;
			}
			else
			{
				float num4 = num;
				maxHeight = num4;
				maxWidth = num2;
			}
			_labelAnnotation.Draw(text, rectVertices[num3], color, maxWidth, maxHeight);
			_relativeKeypointsAnnotation.Draw((IList<LocationData.Types.RelativeKeypoint>)target.LocationData.RelativeKeypoints);
		}
	}

	private Color GetColor(float score, float threshold)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		float num = (score - threshold) / (1f - threshold);
		Color result = Color.HSVToRGB(Mathf.Lerp(90f, 0f, num) / 360f, 1f, 1f);
		if (num < 0f)
		{
			result.a = 0.5f;
		}
		return result;
	}
}
