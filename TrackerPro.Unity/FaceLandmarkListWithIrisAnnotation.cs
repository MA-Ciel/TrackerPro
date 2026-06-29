using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class FaceLandmarkListWithIrisAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private FaceLandmarkListAnnotation _faceLandmarkListAnnotation;

	[SerializeField]
	private IrisLandmarkListAnnotation _leftIrisLandmarkListAnnotation;

	[SerializeField]
	private IrisLandmarkListAnnotation _rightIrisLandmarkListAnnotation;

	private const int _FaceLandmarkCount = 468;

	private const int _IrisLandmarkCount = 5;

	public override bool isMirrored
	{
		set
		{
			_faceLandmarkListAnnotation.isMirrored = value;
			_leftIrisLandmarkListAnnotation.isMirrored = value;
			_rightIrisLandmarkListAnnotation.isMirrored = value;
			base.isMirrored = value;
		}
	}

	public override RotationAngle rotationAngle
	{
		set
		{
			_faceLandmarkListAnnotation.rotationAngle = value;
			_leftIrisLandmarkListAnnotation.rotationAngle = value;
			_rightIrisLandmarkListAnnotation.rotationAngle = value;
			base.rotationAngle = value;
		}
	}

	public void SetFaceLandmarkColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_faceLandmarkListAnnotation.SetLandmarkColor(color);
	}

	public void SetIrisLandmarkColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_leftIrisLandmarkListAnnotation.SetLandmarkColor(color);
		_rightIrisLandmarkListAnnotation.SetLandmarkColor(color);
	}

	public void SetFaceLandmarkRadius(float radius)
	{
		_faceLandmarkListAnnotation.SetLandmarkRadius(radius);
	}

	public void SetIrisLandmarkRadius(float radius)
	{
		_leftIrisLandmarkListAnnotation.SetLandmarkRadius(radius);
		_rightIrisLandmarkListAnnotation.SetLandmarkRadius(radius);
	}

	public void SetFaceConnectionColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_faceLandmarkListAnnotation.SetConnectionColor(color);
	}

	public void SetFaceConnectionWidth(float width)
	{
		_faceLandmarkListAnnotation.SetConnectionWidth(width);
	}

	public void SetIrisCircleColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_leftIrisLandmarkListAnnotation.SetCircleColor(color);
		_rightIrisLandmarkListAnnotation.SetCircleColor(color);
	}

	public void SetIrisCircleWidth(float width)
	{
		_leftIrisLandmarkListAnnotation.SetCircleWidth(width);
		_rightIrisLandmarkListAnnotation.SetCircleWidth(width);
	}

	public void Draw(IList<NormalizedLandmark> target, bool visualizeZ = false, int circleVertices = 128)
	{
		var (target2, target3, target4) = PartitionLandmarkList(target);
		DrawFaceLandmarkList(target2, visualizeZ);
		DrawLeftIrisLandmarkList(target3, visualizeZ, circleVertices);
		DrawRightIrisLandmarkList(target4, visualizeZ, circleVertices);
	}

	public void Draw(NormalizedLandmarkList target, bool visualizeZ = false, int circleVertices = 128)
	{
		Draw((IList<NormalizedLandmark>)target.Landmark, visualizeZ, circleVertices);
	}

	public void DrawFaceLandmarkList(IList<NormalizedLandmark> target, bool visualizeZ = false)
	{
		_faceLandmarkListAnnotation.Draw(target, visualizeZ);
	}

	public void DrawLeftIrisLandmarkList(IList<NormalizedLandmark> target, bool visualizeZ = false, int circleVertices = 128)
	{
		_leftIrisLandmarkListAnnotation.Draw(target, visualizeZ, circleVertices);
	}

	public void DrawRightIrisLandmarkList(IList<NormalizedLandmark> target, bool visualizeZ = false, int circleVertices = 128)
	{
		_rightIrisLandmarkListAnnotation.Draw(target, visualizeZ, circleVertices);
	}

	private static (IList<NormalizedLandmark>, IList<NormalizedLandmark>, IList<NormalizedLandmark>) PartitionLandmarkList(IList<NormalizedLandmark> landmarks)
	{
		if (landmarks == null)
		{
			return (null, null, null);
		}
		IEnumerator<NormalizedLandmark> enumerator = landmarks.GetEnumerator();
		List<NormalizedLandmark> list = new List<NormalizedLandmark>(468);
		for (int i = 0; i < 468; i++)
		{
			if (enumerator.MoveNext())
			{
				list.Add(enumerator.Current);
			}
		}
		if (list.Count < 468)
		{
			return (null, null, null);
		}
		List<NormalizedLandmark> list2 = new List<NormalizedLandmark>(5);
		for (int j = 0; j < 5; j++)
		{
			if (enumerator.MoveNext())
			{
				list2.Add(enumerator.Current);
			}
		}
		if (list2.Count < 5)
		{
			return (list, null, null);
		}
		List<NormalizedLandmark> list3 = new List<NormalizedLandmark>(5);
		for (int k = 0; k < 5; k++)
		{
			if (enumerator.MoveNext())
			{
				list3.Add(enumerator.Current);
			}
		}
		(List<NormalizedLandmark>, List<NormalizedLandmark>, List<NormalizedLandmark>) tuple = ((list3.Count < 5) ? (list, list2, null) : (list, list2, list3));
		return (tuple.Item1, tuple.Item2, tuple.Item3);
	}
}
