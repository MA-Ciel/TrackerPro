using UnityEngine;

namespace TrackerPro.Unity.CoordinateSystem;

public static class RealWorldCoordinate
{
	public static Vector3 RealWorldToLocalPoint(float x, float y, float z, Vector3 scale, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		float num2;
		float num3;
		if (!IsInverted(imageRotation))
		{
			float num = y;
			num2 = num;
			num3 = x;
		}
		else
		{
			float num = x;
			num2 = num;
			num3 = y;
		}
		float num4 = (IsXReversed(imageRotation, isMirrored) ? (0f - num3) : num3);
		float num5 = (IsYReversed(imageRotation, isMirrored) ? (0f - num2) : num2);
		return Vector3.Scale(new Vector3(num4, num5, z), scale);
	}

	public static Vector3 RealWorldToLocalPoint(float x, float y, float z, float scaleX = 1f, float scaleY = 1f, float scaleZ = 1f, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return RealWorldToLocalPoint(x, y, z, new Vector3(scaleX, scaleY, scaleZ), imageRotation, isMirrored);
	}

	public static Vector3 GetPoint(this Rect _, Landmark landmark, Vector3 scale, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return RealWorldToLocalPoint(landmark.X, landmark.Y, landmark.Z, scale, imageRotation, isMirrored);
	}

	public static bool IsXReversed(RotationAngle rotationAngle, bool isMirrored = false)
	{
		if (!isMirrored)
		{
			if (rotationAngle != RotationAngle.Rotation90)
			{
				return rotationAngle == RotationAngle.Rotation180;
			}
			return true;
		}
		if (rotationAngle != 0)
		{
			return rotationAngle == RotationAngle.Rotation90;
		}
		return true;
	}

	public static bool IsYReversed(RotationAngle rotationAngle, bool isMirrored = false)
	{
		if (!isMirrored)
		{
			if (rotationAngle != 0)
			{
				return rotationAngle == RotationAngle.Rotation90;
			}
			return true;
		}
		if (rotationAngle != 0)
		{
			return rotationAngle == RotationAngle.Rotation270;
		}
		return true;
	}

	public static bool IsInverted(RotationAngle rotationAngle)
	{
		if (rotationAngle != RotationAngle.Rotation90)
		{
			return rotationAngle == RotationAngle.Rotation270;
		}
		return true;
	}
}
