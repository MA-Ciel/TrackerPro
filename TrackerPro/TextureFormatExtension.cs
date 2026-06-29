using UnityEngine;

namespace TrackerPro;

public static class TextureFormatExtension
{
	public static ImageFormat.Types.Format ToImageFormat(this TextureFormat textureFormat)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if ((int)textureFormat <= 18)
		{
			switch (textureFormat - 1)
			{
			default:
				if ((int)textureFormat != 14)
				{
					if ((int)textureFormat != 18)
					{
						break;
					}
					return ImageFormat.Types.Format.Vec32F1;
				}
				return ImageFormat.Types.Format.Sbgra;
			case 2:
				return ImageFormat.Types.Format.Srgb;
			case 3:
				return ImageFormat.Types.Format.Srgba;
			case 0:
				return ImageFormat.Types.Format.Gray8;
			case 1:
				break;
			}
		}
		else
		{
			if ((int)textureFormat == 19)
			{
				return ImageFormat.Types.Format.Vec32F2;
			}
			if ((int)textureFormat == 73)
			{
				return ImageFormat.Types.Format.Srgb48;
			}
			if ((int)textureFormat == 74)
			{
				return ImageFormat.Types.Format.Srgba64;
			}
		}
		return ImageFormat.Types.Format.Unknown;
	}
}
