using UnityEngine;

namespace TrackerPro.Unity.CoordinateSystem;

public static class ImageCoordinate
{
	public static Vector3 ImageToLocalPoint(int x, int y, int z, float xMin, float xMax, float yMin, float yMax, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		int num2;
		int num3;
		if (!IsInverted(imageRotation))
		{
			int num = y;
			num2 = num;
			num3 = x;
		}
		else
		{
			int num = x;
			num2 = num;
			num3 = y;
		}
		float num4 = xMax - xMin;
		float num5 = yMax - yMin;
		float num6 = num4;
		float num7 = (float)(IsXReversed(imageRotation, isMirrored) ? (imageWidth - num3) : num3) * num6 / (float)imageWidth + xMin;
		float num8 = (float)(IsYReversed(imageRotation, isMirrored) ? (imageHeight - num2) : num2) * num5 / (float)imageHeight + yMin;
		return new Vector3(num7, num8, (float)z);
	}

	public static Vector3 ImageToPoint(Rect rectangle, int x, int y, int z, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		return ImageToLocalPoint(x, y, z, ((Rect)(ref rectangle)).xMin, ((Rect)(ref rectangle)).xMax, ((Rect)(ref rectangle)).yMin, ((Rect)(ref rectangle)).yMax, imageWidth, imageHeight, imageRotation, isMirrored);
	}

	public static Vector3 ImageToPoint(Rect rectangle, Vector3Int position, Vector2Int imageSize, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		return ImageToPoint(rectangle, ((Vector3Int)(ref position)).x, ((Vector3Int)(ref position)).y, ((Vector3Int)(ref position)).z, ((Vector2Int)(ref imageSize)).x, ((Vector2Int)(ref imageSize)).y, imageRotation, isMirrored);
	}

	public static Vector3 ImageToPoint(Rect rectangle, int x, int y, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return ImageToLocalPoint(x, y, 0, ((Rect)(ref rectangle)).xMin, ((Rect)(ref rectangle)).xMax, ((Rect)(ref rectangle)).yMin, ((Rect)(ref rectangle)).yMax, imageWidth, imageHeight, imageRotation, isMirrored);
	}

	public static Vector3 ImageToPoint(Rect rectangle, Vector2Int position, Vector2Int imageSize, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return ImageToPoint(rectangle, ((Vector2Int)(ref position)).x, ((Vector2Int)(ref position)).y, ((Vector2Int)(ref imageSize)).x, ((Vector2Int)(ref imageSize)).y, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToLocalPoint(float normalizedX, float normalizedY, float normalizedZ, float xMin, float xMax, float yMin, float yMax, float zScale, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		float num2;
		float num3;
		if (!IsInverted(imageRotation))
		{
			float num = normalizedY;
			num2 = num;
			num3 = normalizedX;
		}
		else
		{
			float num = normalizedX;
			num2 = num;
			num3 = normalizedY;
		}
		float num4 = (IsXReversed(imageRotation, isMirrored) ? Mathf.LerpUnclamped(xMax, xMin, num3) : Mathf.LerpUnclamped(xMin, xMax, num3));
		float num5 = (IsYReversed(imageRotation, isMirrored) ? Mathf.LerpUnclamped(yMax, yMin, num2) : Mathf.LerpUnclamped(yMin, yMax, num2));
		float num6 = zScale * normalizedZ;
		return new Vector3(num4, num5, num6);
	}

	public static Vector3 ImageNormalizedToPoint(Rect rectangle, float normalizedX, float normalizedY, float normalizedZ, float zScale, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToLocalPoint(normalizedX, normalizedY, normalizedZ, ((Rect)(ref rectangle)).xMin, ((Rect)(ref rectangle)).xMax, ((Rect)(ref rectangle)).yMin, ((Rect)(ref rectangle)).yMax, zScale, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToPoint(Rect rectangle, Vector3 position, float zScale, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToPoint(rectangle, position.x, position.y, position.z, zScale, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToLocalPoint(float normalizedX, float normalizedY, float normalizedZ, float xMin, float xMax, float yMin, float yMax, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		float zScale = (IsInverted(imageRotation) ? (yMax - yMin) : (xMax - xMin));
		return ImageNormalizedToLocalPoint(normalizedX, normalizedY, normalizedZ, xMin, xMax, yMin, yMax, zScale, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToPoint(Rect rectangle, float normalizedX, float normalizedY, float normalizedZ, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToLocalPoint(normalizedX, normalizedY, normalizedZ, ((Rect)(ref rectangle)).xMin, ((Rect)(ref rectangle)).xMax, ((Rect)(ref rectangle)).yMin, ((Rect)(ref rectangle)).yMax, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToPoint(Rect rectangle, Vector3 position, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToPoint(rectangle, position.x, position.y, position.z, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToPoint(Rect rectangle, float normalizedX, float normalizedY, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToPoint(rectangle, normalizedX, normalizedY, 0f, imageRotation, isMirrored);
	}

	public static Vector3 ImageNormalizedToPoint(Rect rectangle, Vector2 position, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToPoint(rectangle, position.x, position.y, imageRotation, isMirrored);
	}

	public static Vector3[] ImageToRectVertices(Rect rectangle, int xMin, int yMin, int width, int height, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ImageToPoint(rectangle, xMin, yMin + height, imageWidth, imageHeight, imageRotation, isMirrored);
		return GetRectVertices(q: Vector2.op_Implicit(ImageToPoint(rectangle, xMin + width, yMin, imageWidth, imageHeight, imageRotation, isMirrored)), p: Vector2.op_Implicit(val));
	}

	public static Vector3[] ImageToRectVertices(Rect rectangle, int xMin, int yMin, int width, int height, Vector2Int imageSize, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ImageToRectVertices(rectangle, xMin, yMin, width, height, ((Vector2Int)(ref imageSize)).x, ((Vector2Int)(ref imageSize)).y, imageRotation, isMirrored);
	}

	public static Vector3[] ImageNormalizedToRectVertices(Rect rectangle, float normalizedXMin, float normalizedYMin, float normalizedWidth, float normalizedHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ImageNormalizedToPoint(rectangle, normalizedXMin, normalizedYMin + normalizedHeight, imageRotation, isMirrored);
		return GetRectVertices(q: Vector2.op_Implicit(ImageNormalizedToPoint(rectangle, normalizedXMin + normalizedWidth, normalizedYMin, imageRotation, isMirrored)), p: Vector2.op_Implicit(val));
	}

	public static Vector3[] ImageToRectVertices(Rect rectangle, int xCenter, int yCenter, int width, int height, float rotation, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		bool num = IsInverted(imageRotation);
		int num3;
		int num4;
		if (!IsInverted(imageRotation))
		{
			int num2 = height;
			num3 = num2;
			num4 = width;
		}
		else
		{
			int num2 = width;
			num3 = num2;
			num4 = height;
		}
		Vector3 val = ImageToPoint(rectangle, xCenter, yCenter, imageWidth, imageHeight, imageRotation, isMirrored);
		bool flag = num ^ IsXReversed(imageRotation, isMirrored) ^ IsYReversed(imageRotation, isMirrored);
		Quaternion val2 = Quaternion.Euler(0f, 0f, (float)((!flag) ? 1 : (-1)) * 57.29578f * rotation);
		Vector3 val3 = val2 * new Vector3((float)(-num4 / 2), (float)(-num3 / 2), 0f);
		Vector3 val4 = val2 * new Vector3((float)(-num4 / 2), (float)(num3 / 2), 0f);
		return (Vector3[])(object)new Vector3[4]
		{
			val + val3,
			val + val4,
			val - val3,
			val - val4
		};
	}

	public static Vector3[] ImageToRectVertices(Rect rectangle, int xCenter, int yCenter, int width, int height, float rotation, Vector2Int imageSize, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ImageToRectVertices(rectangle, xCenter, yCenter, width, height, rotation, ((Vector2Int)(ref imageSize)).x, ((Vector2Int)(ref imageSize)).y, imageRotation, isMirrored);
	}

	public static Vector3[] ImageNormalizedToRectVertices(Rect rectangle, float normalizedXCenter, float normalizedYCenter, float normalizedWidth, float normalizedHeight, float rotation, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsInverted(imageRotation);
		float num = ((Rect)(ref rectangle)).width * (flag ? normalizedHeight : normalizedWidth);
		float num2 = ((Rect)(ref rectangle)).height * (flag ? normalizedWidth : normalizedHeight);
		Vector3 val = ImageNormalizedToPoint(rectangle, normalizedXCenter, normalizedYCenter, imageRotation, isMirrored);
		bool flag2 = flag ^ IsXReversed(imageRotation, isMirrored) ^ IsYReversed(imageRotation, isMirrored);
		Quaternion val2 = Quaternion.Euler(0f, 0f, (float)((!flag2) ? 1 : (-1)) * 57.29578f * rotation);
		Vector3 val3 = val2 * new Vector3((0f - num) / 2f, (0f - num2) / 2f, 0f);
		Vector3 val4 = val2 * new Vector3((0f - num) / 2f, num2 / 2f, 0f);
		return (Vector3[])(object)new Vector3[4]
		{
			val + val3,
			val + val4,
			val - val3,
			val - val4
		};
	}

	private static Vector3[] GetRectVertices(Vector2 p, Vector2 q)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(p.x, q.x);
		float num2 = Mathf.Max(p.x, q.x);
		float num3 = Mathf.Min(p.y, q.y);
		float num4 = Mathf.Max(p.y, q.y);
		Vector3 val = default(Vector3);
		((Vector3)(ref val))._002Ector(num, num3);
		Vector3 val2 = default(Vector3);
		((Vector3)(ref val2))._002Ector(num, num4);
		Vector3 val3 = default(Vector3);
		((Vector3)(ref val3))._002Ector(num2, num4);
		Vector3 val4 = default(Vector3);
		((Vector3)(ref val4))._002Ector(num2, num3);
		return (Vector3[])(object)new Vector3[4] { val, val2, val3, val4 };
	}

	public static Vector2 GetPoint(this Rect rectangle, LocationData.Types.RelativeKeypoint relativeKeypoint, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.op_Implicit(ImageNormalizedToPoint(rectangle, relativeKeypoint.X, relativeKeypoint.Y, imageRotation, isMirrored));
	}

	public static Vector3 GetPoint(this Rect rectangle, NormalizedLandmark normalizedLandmark, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToPoint(rectangle, normalizedLandmark.X, normalizedLandmark.Y, normalizedLandmark.Z, imageRotation, isMirrored);
	}

	public static Vector3[] GetRectVertices(this Rect rectangle, LocationData.Types.BoundingBox boundingBox, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ImageToRectVertices(rectangle, boundingBox.Xmin, boundingBox.Ymin, boundingBox.Width, boundingBox.Height, imageWidth, imageHeight, imageRotation, isMirrored);
	}

	public static Vector3[] GetRectVertices(this Rect rectangle, LocationData.Types.BoundingBox boundingBox, Vector2Int imageSize, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return ImageToRectVertices(rectangle, boundingBox.Xmin, boundingBox.Ymin, boundingBox.Width, boundingBox.Height, imageSize, imageRotation, isMirrored);
	}

	public static Vector3[] GetRectVertices(this Rect rectangle, LocationData.Types.RelativeBoundingBox boundingBox, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToRectVertices(rectangle, boundingBox.Xmin, boundingBox.Ymin, boundingBox.Width, boundingBox.Height, imageRotation, isMirrored);
	}

	public static Vector3[] GetRectVertices(this Rect rectangle, Rect rect, int imageWidth, int imageHeight, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ImageToRectVertices(rectangle, rect.XCenter, rect.YCenter, rect.Width, rect.Height, rect.Rotation, imageWidth, imageHeight, imageRotation, isMirrored);
	}

	public static Vector3[] GetRectVertices(this Rect rectangle, Rect rect, Vector2Int imageSize, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return ImageToRectVertices(rectangle, rect.XCenter, rect.YCenter, rect.Width, rect.Height, rect.Rotation, imageSize, imageRotation, isMirrored);
	}

	public static Vector3[] GetRectVertices(this Rect rectangle, NormalizedRect normalizedRect, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ImageNormalizedToRectVertices(rectangle, normalizedRect.XCenter, normalizedRect.YCenter, normalizedRect.Width, normalizedRect.Height, normalizedRect.Rotation, imageRotation, isMirrored);
	}

	public static Vector2 PointToImageNormalized(this Rect rectangle, Vector2 localPosition, RotationAngle imageRotation = RotationAngle.Rotation0, bool isMirrored = false)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		float num = (IsXReversed(imageRotation, isMirrored) ? Mathf.InverseLerp(((Rect)(ref rectangle)).width / 2f, (0f - ((Rect)(ref rectangle)).width) / 2f, localPosition.x) : Mathf.InverseLerp((0f - ((Rect)(ref rectangle)).width) / 2f, ((Rect)(ref rectangle)).width / 2f, localPosition.x));
		float num2 = (IsYReversed(imageRotation, isMirrored) ? Mathf.InverseLerp(((Rect)(ref rectangle)).height / 2f, (0f - ((Rect)(ref rectangle)).height) / 2f, localPosition.y) : Mathf.InverseLerp((0f - ((Rect)(ref rectangle)).height) / 2f, ((Rect)(ref rectangle)).height / 2f, localPosition.y));
		if (!IsInverted(imageRotation))
		{
			return new Vector2(num, num2);
		}
		return new Vector2(num2, num);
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
