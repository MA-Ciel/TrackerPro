using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class PoseLandmarkListAnnotation : HierarchicalAnnotation
{
	[Flags]
	public enum BodyParts : short
	{
		None = 0,
		Face = 1,
		LeftArm = 4,
		LeftHand = 8,
		RightArm = 0x10,
		RightHand = 0x20,
		LowerBody = 0x40,
		All = 0x7F
	}

	[SerializeField]
	public PointListAnnotation _landmarkListAnnotation;

	[SerializeField]
	private ConnectionListAnnotation _connectionListAnnotation;

	[SerializeField]
	private Color _leftLandmarkColor = Color.green;

	[SerializeField]
	private Color _rightLandmarkColor = Color.green;

	private const int _LandmarkCount = 33;

	private static readonly int[] _LeftLandmarks = new int[16]
	{
		1, 2, 3, 7, 9, 11, 13, 15, 17, 19,
		21, 23, 25, 27, 29, 31
	};

	private static readonly int[] _RightLandmarks = new int[16]
	{
		4, 5, 6, 8, 10, 12, 14, 16, 18, 20,
		22, 24, 26, 28, 30, 32
	};

	private static readonly List<(int, int)> _Connections = new List<(int, int)>
	{
		(0, 1),
		(1, 2),
		(2, 3),
		(3, 7),
		(0, 4),
		(4, 5),
		(5, 6),
		(6, 8),
		(9, 10),
		(11, 13),
		(13, 15),
		(15, 17),
		(15, 19),
		(15, 21),
		(17, 19),
		(12, 14),
		(14, 16),
		(16, 18),
		(16, 20),
		(16, 22),
		(18, 20),
		(11, 12),
		(12, 24),
		(24, 23),
		(23, 11),
		(23, 25),
		(25, 27),
		(27, 29),
		(27, 31),
		(29, 31),
		(24, 26),
		(26, 28),
		(28, 30),
		(28, 32),
		(30, 32)
	};

	public override bool isMirrored
	{
		set
		{
			_landmarkListAnnotation.isMirrored = value;
			_connectionListAnnotation.isMirrored = value;
			base.isMirrored = value;
		}
	}

	public override RotationAngle rotationAngle
	{
		set
		{
			_landmarkListAnnotation.rotationAngle = value;
			_connectionListAnnotation.rotationAngle = value;
			base.rotationAngle = value;
		}
	}

	public PointAnnotation this[int index] => _landmarkListAnnotation[index];

	private void Start()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		_landmarkListAnnotation.Fill(33);
		ApplyLeftLandmarkColor(_leftLandmarkColor);
		ApplyRightLandmarkColor(_rightLandmarkColor);
		_connectionListAnnotation.Fill(_Connections, _landmarkListAnnotation);
	}

	public void SetLeftLandmarkColor(Color leftLandmarkColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_leftLandmarkColor = leftLandmarkColor;
		ApplyLeftLandmarkColor(_leftLandmarkColor);
	}

	public void SetRightLandmarkColor(Color rightLandmarkColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_rightLandmarkColor = rightLandmarkColor;
		ApplyRightLandmarkColor(_rightLandmarkColor);
	}

	public void SetLandmarkRadius(float landmarkRadius)
	{
		_landmarkListAnnotation.SetRadius(landmarkRadius);
	}

	public void SetConnectionColor(Color connectionColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_connectionListAnnotation.SetColor(connectionColor);
	}

	public void SetConnectionWidth(float connectionWidth)
	{
		_connectionListAnnotation.SetLineWidth(connectionWidth);
	}

	public void Draw(IList<Landmark> target, Vector3 scale, bool visualizeZ = false)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(target))
		{
			_landmarkListAnnotation.Draw(target, scale, visualizeZ);
			_connectionListAnnotation.Redraw();
		}
	}

	public void Draw(LandmarkList target, Vector3 scale, bool visualizeZ = false)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Draw((IList<Landmark>)(target?.Landmark), scale, visualizeZ);
	}

	public void Draw(IList<NormalizedLandmark> target, BodyParts mask, bool visualizeZ = false)
	{
		if (ActivateFor(target))
		{
			_landmarkListAnnotation.Draw(target, visualizeZ);
			ApplyMask(mask);
			_connectionListAnnotation.Redraw();
		}
	}

	public void Draw(NormalizedLandmarkList target, BodyParts mask, bool visualizeZ = false)
	{
		Draw((IList<NormalizedLandmark>)(target?.Landmark), mask, visualizeZ);
	}

	public void Draw(IList<NormalizedLandmark> target, bool visualizeZ = false)
	{
		Draw(target, BodyParts.All, visualizeZ);
	}

	public void Draw(NormalizedLandmarkList target, bool visualizeZ = false)
	{
		Draw((IList<NormalizedLandmark>)(target?.Landmark), BodyParts.All, visualizeZ);
	}

	private void ApplyLeftLandmarkColor(Color color)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (((!((Object)(object)_landmarkListAnnotation == (Object)null)) ? _landmarkListAnnotation.count : 0) >= 33)
		{
			int[] leftLandmarks = _LeftLandmarks;
			foreach (int index in leftLandmarks)
			{
				_landmarkListAnnotation[index].SetColor(color);
			}
		}
	}

	private void ApplyRightLandmarkColor(Color color)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (((!((Object)(object)_landmarkListAnnotation == (Object)null)) ? _landmarkListAnnotation.count : 0) >= 33)
		{
			int[] rightLandmarks = _RightLandmarks;
			foreach (int index in rightLandmarks)
			{
				_landmarkListAnnotation[index].SetColor(color);
			}
		}
	}

	private void ApplyMask(BodyParts mask)
	{
		if (mask == BodyParts.All)
		{
			return;
		}
		if (!mask.HasFlag(BodyParts.Face))
		{
			for (int i = 0; i <= 10; i++)
			{
				_landmarkListAnnotation[i].SetActive(isActive: false);
			}
		}
		if (!mask.HasFlag(BodyParts.LeftArm))
		{
			_landmarkListAnnotation[13].SetActive(isActive: false);
		}
		if (!mask.HasFlag(BodyParts.LeftHand))
		{
			_landmarkListAnnotation[15].SetActive(isActive: false);
			_landmarkListAnnotation[17].SetActive(isActive: false);
			_landmarkListAnnotation[19].SetActive(isActive: false);
			_landmarkListAnnotation[21].SetActive(isActive: false);
		}
		if (!mask.HasFlag(BodyParts.RightArm))
		{
			_landmarkListAnnotation[14].SetActive(isActive: false);
		}
		if (!mask.HasFlag(BodyParts.RightHand))
		{
			_landmarkListAnnotation[16].SetActive(isActive: false);
			_landmarkListAnnotation[18].SetActive(isActive: false);
			_landmarkListAnnotation[20].SetActive(isActive: false);
			_landmarkListAnnotation[22].SetActive(isActive: false);
		}
		if (!mask.HasFlag(BodyParts.LowerBody))
		{
			for (int j = 25; j <= 32; j++)
			{
				_landmarkListAnnotation[j].SetActive(isActive: false);
			}
		}
	}
}
