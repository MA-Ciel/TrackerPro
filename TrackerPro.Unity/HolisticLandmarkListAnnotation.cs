using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class HolisticLandmarkListAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private FaceLandmarkListWithIrisAnnotation _faceLandmarkListAnnotation;

	[SerializeField]
	private PoseLandmarkListAnnotation _poseLandmarkListAnnotation;

	[SerializeField]
	private HandLandmarkListAnnotation _leftHandLandmarkListAnnotation;

	[SerializeField]
	private HandLandmarkListAnnotation _rightHandLandmarkListAnnotation;

	[SerializeField]
	private ConnectionListAnnotation _connectionListAnnotation;

	public override bool isMirrored
	{
		set
		{
			_faceLandmarkListAnnotation.isMirrored = value;
			_poseLandmarkListAnnotation.isMirrored = value;
			_leftHandLandmarkListAnnotation.isMirrored = value;
			_rightHandLandmarkListAnnotation.isMirrored = value;
			_connectionListAnnotation.isMirrored = value;
			base.isMirrored = value;
		}
	}

	public override RotationAngle rotationAngle
	{
		set
		{
			_faceLandmarkListAnnotation.rotationAngle = value;
			_poseLandmarkListAnnotation.rotationAngle = value;
			_leftHandLandmarkListAnnotation.rotationAngle = value;
			_rightHandLandmarkListAnnotation.rotationAngle = value;
			_connectionListAnnotation.rotationAngle = value;
			base.rotationAngle = value;
		}
	}

	private void Start()
	{
		_leftHandLandmarkListAnnotation.SetHandedness(HandLandmarkListAnnotation.Hand.Left);
		_rightHandLandmarkListAnnotation.SetHandedness(HandLandmarkListAnnotation.Hand.Right);
		_connectionListAnnotation.Fill(2);
	}

	public void Draw(IList<NormalizedLandmark> faceLandmarks, IList<NormalizedLandmark> poseLandmarks, IList<NormalizedLandmark> leftHandLandmarks, IList<NormalizedLandmark> rightHandLandmarks, bool visualizeZ = false, int circleVertices = 128)
	{
		PoseLandmarkListAnnotation.BodyParts bodyParts = PoseLandmarkListAnnotation.BodyParts.All;
		if (faceLandmarks != null)
		{
			bodyParts ^= PoseLandmarkListAnnotation.BodyParts.Face;
		}
		if (leftHandLandmarks != null)
		{
			bodyParts ^= PoseLandmarkListAnnotation.BodyParts.LeftHand;
		}
		if (rightHandLandmarks != null)
		{
			bodyParts ^= PoseLandmarkListAnnotation.BodyParts.RightHand;
		}
		_faceLandmarkListAnnotation.Draw(faceLandmarks, visualizeZ, circleVertices);
		_poseLandmarkListAnnotation.Draw(poseLandmarks, bodyParts, visualizeZ);
		_leftHandLandmarkListAnnotation.Draw(leftHandLandmarks, visualizeZ);
		_rightHandLandmarkListAnnotation.Draw(rightHandLandmarks, visualizeZ);
		RedrawWristJoints();
	}

	public void Draw(NormalizedLandmarkList faceLandmarks, NormalizedLandmarkList poseLandmarks, NormalizedLandmarkList leftHandLandmarks, NormalizedLandmarkList rightHandLandmarks, bool visualizeZ = false, int circleVertices = 128)
	{
		Draw((IList<NormalizedLandmark>)(faceLandmarks?.Landmark), (IList<NormalizedLandmark>)(poseLandmarks?.Landmark), (IList<NormalizedLandmark>)(leftHandLandmarks?.Landmark), (IList<NormalizedLandmark>)(rightHandLandmarks?.Landmark), visualizeZ, circleVertices);
	}

	private void RedrawWristJoints()
	{
		if (_connectionListAnnotation[0].isEmpty)
		{
			_connectionListAnnotation[0].Draw(new Connection(_poseLandmarkListAnnotation[13], _leftHandLandmarkListAnnotation[0]));
		}
		if (_connectionListAnnotation[1].isEmpty)
		{
			_connectionListAnnotation[1].Draw(new Connection(_poseLandmarkListAnnotation[14], _rightHandLandmarkListAnnotation[0]));
		}
		_connectionListAnnotation.Redraw();
	}
}
