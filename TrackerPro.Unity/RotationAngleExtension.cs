using UnityEngine;

namespace TrackerPro.Unity;

public static class RotationAngleExtension
{
	public static RotationAngle Add(this RotationAngle rotationAngle, RotationAngle angle)
	{
		return (RotationAngle)(((int)rotationAngle + (int)angle) % 360);
	}

	public static RotationAngle Subtract(this RotationAngle rotationAngle, RotationAngle angle)
	{
		return (RotationAngle)((rotationAngle - angle) % 360);
	}

	public static RotationAngle Reverse(this RotationAngle rotationAngle)
	{
		return (RotationAngle)((int)(360 - rotationAngle) % 360);
	}

	public static Vector3 GetEulerAngles(this RotationAngle rotationAngle)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(0f, 0f, (float)rotationAngle);
	}
}
