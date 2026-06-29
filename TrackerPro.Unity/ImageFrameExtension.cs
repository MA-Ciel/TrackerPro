using System.Runtime.CompilerServices;
using UnityEngine;

namespace TrackerPro.Unity;

public static class ImageFrameExtension
{
	private delegate TDst ChannelTransformer<TSrc, TDst>(TSrc channel);

	public static bool TryReadChannel(this ImageFrame imageFrame, int channelNumber, byte[] channelData, bool isHorizontallyFlipped = false, bool isVerticallyFlipped = false)
	{
		ImageFormat.Types.Format format = imageFrame.Format();
		int channelCount = ImageFrame.NumberOfChannelsForFormat(format);
		if (!IsChannelNumberValid(channelCount, channelNumber))
		{
			return false;
		}
		if ((uint)(format - 1) <= 2u || (uint)(format - 10) <= 1u)
		{
			return TryReadChannel(imageFrame, channelCount, channelNumber, channelData, isHorizontallyFlipped, isVerticallyFlipped);
		}
		return false;
	}

	public static bool TryReadChannel(this ImageFrame imageFrame, int channelNumber, ushort[] channelData, bool isHorizontallyFlipped = false, bool isVerticallyFlipped = false)
	{
		ImageFormat.Types.Format format = imageFrame.Format();
		int channelCount = ImageFrame.NumberOfChannelsForFormat(format);
		if (!IsChannelNumberValid(channelCount, channelNumber))
		{
			return false;
		}
		if (format == ImageFormat.Types.Format.Gray16 || (uint)(format - 7) <= 1u)
		{
			return TryReadChannel(imageFrame, channelCount, channelNumber, channelData, isHorizontallyFlipped, isVerticallyFlipped);
		}
		return false;
	}

	public static bool TryReadChannel(this ImageFrame imageFrame, int channelNumber, float[] channelData, bool isHorizontallyFlipped = false, bool isVerticallyFlipped = false)
	{
		ImageFormat.Types.Format format = imageFrame.Format();
		int channelCount = ImageFrame.NumberOfChannelsForFormat(format);
		if (!IsChannelNumberValid(channelCount, channelNumber))
		{
			return false;
		}
		if (format == ImageFormat.Types.Format.Vec32F1 || format == ImageFormat.Types.Format.Vec32F2)
		{
			return TryReadChannel(imageFrame, channelCount, channelNumber, channelData, isHorizontallyFlipped, isVerticallyFlipped);
		}
		return false;
	}

	public static bool TryReadChannelNormalized(this ImageFrame imageFrame, int channelNumber, float[] normalizedChannelData, bool isHorizontallyFlipped = false, bool isVerticallyFlipped = false)
	{
		ImageFormat.Types.Format format = imageFrame.Format();
		int channelCount = ImageFrame.NumberOfChannelsForFormat(format);
		if (!IsChannelNumberValid(channelCount, channelNumber))
		{
			return false;
		}
		switch (format)
		{
		case ImageFormat.Types.Format.Srgb:
		case ImageFormat.Types.Format.Srgba:
		case ImageFormat.Types.Format.Gray8:
		case ImageFormat.Types.Format.Lab8:
		case ImageFormat.Types.Format.Sbgra:
			return TryReadChannel<byte, float>(imageFrame, channelCount, channelNumber, ByteNormalizer, normalizedChannelData, isHorizontallyFlipped, isVerticallyFlipped);
		case ImageFormat.Types.Format.Gray16:
		case ImageFormat.Types.Format.Srgb48:
		case ImageFormat.Types.Format.Srgba64:
			return TryReadChannel<ushort, float>(imageFrame, channelCount, channelNumber, UshortNormalizer, normalizedChannelData, isHorizontallyFlipped, isVerticallyFlipped);
		case ImageFormat.Types.Format.Vec32F1:
		case ImageFormat.Types.Format.Vec32F2:
			return TryReadChannel(imageFrame, channelCount, channelNumber, normalizedChannelData, isHorizontallyFlipped, isVerticallyFlipped);
		default:
			return false;
		}
	}

	public static bool TryReadPixelData(this ImageFrame imageFrame, Color32[] colors)
	{
		return imageFrame.Format() switch
		{
			ImageFormat.Types.Format.Srgb => TryReadSrgb(imageFrame, colors), 
			ImageFormat.Types.Format.Srgba => TryReadSrgba(imageFrame, colors), 
			ImageFormat.Types.Format.Sbgra => TryReadSbgra(imageFrame, colors), 
			ImageFormat.Types.Format.Gray8 => TryReadGray8(imageFrame, colors), 
			ImageFormat.Types.Format.Lab8 => TryReadLab8(imageFrame, colors), 
			ImageFormat.Types.Format.Srgb48 => TryReadSrgb48(imageFrame, colors), 
			ImageFormat.Types.Format.Srgba64 => TryReadSrgba64(imageFrame, colors), 
			ImageFormat.Types.Format.Gray16 => TryReadGray16(imageFrame, colors), 
			ImageFormat.Types.Format.Vec32F1 => TryReadVec32f1(imageFrame, colors), 
			ImageFormat.Types.Format.Vec32F2 => TryReadVec32f2(imageFrame, colors), 
			_ => false, 
		};
	}

	private unsafe static bool TryReadChannel<T>(ImageFrame imageFrame, int channelCount, int channelNumber, T[] channelData, bool isHorizontallyFlipped, bool isVerticallyFlipped) where T : unmanaged
	{
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (channelData.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		int num5 = imageFrame.ByteDepth();
		fixed (T* ptr2 = channelData)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			ptr += num5 * channelNumber;
			if (isVerticallyFlipped)
			{
				if (isHorizontallyFlipped)
				{
					T* ptr3 = ptr2 + num - 1;
					for (int i = 0; i < num2; i++)
					{
						T* ptr4 = (T*)ptr;
						for (int j = 0; j < num; j++)
						{
							*(ptr3--) = *ptr4;
							ptr4 += channelCount;
						}
						ptr += num4;
						ptr3 += 2 * num;
					}
				}
				else
				{
					T* ptr5 = ptr2;
					for (int k = 0; k < num2; k++)
					{
						T* ptr6 = (T*)ptr;
						for (int l = 0; l < num; l++)
						{
							*(ptr5++) = *ptr6;
							ptr6 += channelCount;
						}
						ptr += num4;
					}
				}
			}
			else if (isHorizontallyFlipped)
			{
				T* ptr7 = ptr2 + num3 - 1;
				for (int m = 0; m < num2; m++)
				{
					T* ptr8 = (T*)ptr;
					for (int n = 0; n < num; n++)
					{
						*(ptr7--) = *ptr8;
						ptr8 += channelCount;
					}
					ptr += num4;
				}
			}
			else
			{
				T* ptr9 = ptr2 + num * (num2 - 1);
				for (int num6 = 0; num6 < num2; num6++)
				{
					T* ptr10 = (T*)ptr;
					for (int num7 = 0; num7 < num; num7++)
					{
						*(ptr9++) = *ptr10;
						ptr10 += channelCount;
					}
					ptr += num4;
					ptr9 -= 2 * num;
				}
			}
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private unsafe static bool TryReadChannel<TSrc, TDst>(ImageFrame imageFrame, int channelCount, int channelNumber, ChannelTransformer<TSrc, TDst> transformer, TDst[] channelData, bool isHorizontallyFlipped, bool isVerticallyFlipped) where TSrc : unmanaged where TDst : unmanaged
	{
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (channelData.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		int num5 = imageFrame.ByteDepth();
		fixed (TDst* ptr2 = channelData)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			ptr += num5 * channelNumber;
			if (isVerticallyFlipped)
			{
				if (isHorizontallyFlipped)
				{
					TDst* ptr3 = ptr2 + num - 1;
					for (int i = 0; i < num2; i++)
					{
						TSrc* ptr4 = (TSrc*)ptr;
						for (int j = 0; j < num; j++)
						{
							*(ptr3--) = transformer(*ptr4);
							ptr4 += channelCount;
						}
						ptr += num4;
						ptr3 += 2 * num;
					}
				}
				else
				{
					TDst* ptr5 = ptr2;
					for (int k = 0; k < num2; k++)
					{
						TSrc* ptr6 = (TSrc*)ptr;
						for (int l = 0; l < num; l++)
						{
							*(ptr5++) = transformer(*ptr6);
							ptr6 += channelCount;
						}
						ptr += num4;
					}
				}
			}
			else if (isHorizontallyFlipped)
			{
				TDst* ptr7 = ptr2 + num3 - 1;
				for (int m = 0; m < num2; m++)
				{
					TSrc* ptr8 = (TSrc*)ptr;
					for (int n = 0; n < num; n++)
					{
						*(ptr7--) = transformer(*ptr8);
						ptr8 += channelCount;
					}
					ptr += num4;
				}
			}
			else
			{
				TDst* ptr9 = ptr2 + num * (num2 - 1);
				for (int num6 = 0; num6 < num2; num6++)
				{
					TSrc* ptr10 = (TSrc*)ptr;
					for (int num7 = 0; num7 < num; num7++)
					{
						*(ptr9++) = transformer(*ptr10);
						ptr10 += channelCount;
					}
					ptr += num4;
					ptr9 -= 2 * num;
				}
			}
		}
		return true;
	}

	private static T Identity<T>(T x)
	{
		return x;
	}

	private static float ByteNormalizer(byte x)
	{
		return (float)(int)x / 255f;
	}

	private static float UshortNormalizer(ushort x)
	{
		return (float)(int)x / 65535f;
	}

	private static bool IsChannelNumberValid(int channelCount, int channelNumber)
	{
		if (channelNumber < 0)
		{
			return false;
		}
		if (channelCount == 0)
		{
			return false;
		}
		if (channelNumber >= channelCount)
		{
			return false;
		}
		return true;
	}

	private unsafe static bool TryReadSrgb(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				byte* ptr4 = ptr;
				for (int j = 0; j < num; j++)
				{
					byte b = *(ptr4++);
					byte b2 = *(ptr4++);
					byte b3 = *(ptr4++);
					Color32* num5 = ptr3;
					ptr3 = (Color32*)((byte*)num5 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num5, new Color32(b, b2, b3, byte.MaxValue));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadSrgba(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				byte* ptr4 = ptr;
				for (int j = 0; j < num; j++)
				{
					byte b = *(ptr4++);
					byte b2 = *(ptr4++);
					byte b3 = *(ptr4++);
					byte b4 = *(ptr4++);
					Color32* num5 = ptr3;
					ptr3 = (Color32*)((byte*)num5 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num5, new Color32(b, b2, b3, b4));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadSbgra(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				byte* ptr4 = ptr;
				for (int j = 0; j < num; j++)
				{
					byte b = *(ptr4++);
					byte b2 = *(ptr4++);
					byte b3 = *(ptr4++);
					byte b4 = *(ptr4++);
					Color32* num5 = ptr3;
					ptr3 = (Color32*)((byte*)num5 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num5, new Color32(b3, b2, b, b4));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadGray8(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				byte* ptr4 = ptr;
				for (int j = 0; j < num; j++)
				{
					byte b = *(ptr4++);
					Color32* num5 = ptr3;
					ptr3 = (Color32*)((byte*)num5 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num5, new Color32(b, b, b, byte.MaxValue));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadLab8(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				byte* ptr4 = ptr;
				for (int j = 0; j < num; j++)
				{
					byte l = *(ptr4++);
					byte a = *(ptr4++);
					byte b = *(ptr4++);
					Color32* num5 = ptr3;
					ptr3 = (Color32*)((byte*)num5 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num5, Lab8ToRgb(l, a, b));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadSrgb48(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				ushort* ptr4 = (ushort*)ptr;
				for (int j = 0; j < num; j++)
				{
					ushort num5 = *(ptr4++);
					ushort num6 = *(ptr4++);
					ushort num7 = *(ptr4++);
					Color32* num8 = ptr3;
					ptr3 = (Color32*)((byte*)num8 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num8, new Color32((byte)(num5 / 255), (byte)(num6 / 255), (byte)(num7 / 255), byte.MaxValue));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadSrgba64(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				ushort* ptr4 = (ushort*)ptr;
				for (int j = 0; j < num; j++)
				{
					ushort num5 = *(ptr4++);
					ushort num6 = *(ptr4++);
					ushort num7 = *(ptr4++);
					ushort num8 = *(ptr4++);
					Color32* num9 = ptr3;
					ptr3 = (Color32*)((byte*)num9 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num9, new Color32((byte)(num5 / 255), (byte)(num6 / 255), (byte)(num7 / 255), (byte)(num8 / 255)));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadGray16(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				ushort* ptr4 = (ushort*)ptr;
				for (int j = 0; j < num; j++)
				{
					ushort num5 = *(ptr4++);
					Color32* num6 = ptr3;
					ptr3 = (Color32*)((byte*)num6 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num6, new Color32((byte)(num5 / 255), (byte)(num5 / 255), (byte)(num5 / 255), byte.MaxValue));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadVec32f1(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				float* ptr4 = (float*)ptr;
				for (int j = 0; j < num; j++)
				{
					float num5 = *(ptr4++);
					Color32* num6 = ptr3;
					ptr3 = (Color32*)((byte*)num6 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num6, new Color32((byte)(num5 * 255f), (byte)(num5 * 255f), (byte)(num5 * 255f), byte.MaxValue));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private unsafe static bool TryReadVec32f2(ImageFrame imageFrame, Color32[] colors)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		int num = imageFrame.Width();
		int num2 = imageFrame.Height();
		int num3 = num * num2;
		if (colors.Length != num3)
		{
			return false;
		}
		int num4 = imageFrame.WidthStep();
		imageFrame.ByteDepth();
		fixed (Color32* ptr2 = colors)
		{
			byte* ptr = (byte*)(void*)imageFrame.MutablePixelData();
			Color32* ptr3 = (Color32*)((byte*)ptr2 + (nint)(num * (num2 - 1)) * (nint)Unsafe.SizeOf<Color32>());
			for (int i = 0; i < num2; i++)
			{
				float* ptr4 = (float*)ptr;
				for (int j = 0; j < num; j++)
				{
					float num5 = *(ptr4++);
					float num6 = *(ptr4++);
					float num7 = Mathf.Sqrt(num5 * num5 + num6 * num6);
					float num8 = Mathf.Atan2(num6, num5);
					Color32* num9 = ptr3;
					ptr3 = (Color32*)((byte*)num9 + Unsafe.SizeOf<Color32>());
					Unsafe.Write(num9, Color32.op_Implicit(Color.HSVToRGB(num7, 1f, num8)));
				}
				ptr += num4;
				ptr3 = (Color32*)((byte*)ptr3 - (nint)(2 * num) * (nint)Unsafe.SizeOf<Color32>());
			}
		}
		return true;
	}

	private static (float, float, float) Lab8ToXYZ(byte l, sbyte a, sbyte b)
	{
		float num = 0.20689656f;
		float num2 = 903.3f;
		float num3 = (float)(l + 16) / 116f;
		float num4 = (float)a / 500f + num3;
		float num5 = num3 - (float)b / 200f;
		float num6 = ((num4 > num) ? (num4 * num4 * num4) : ((116f * num4 - 16f) / num2));
		float item = ((num3 > num) ? (num3 * num3 * num3) : ((116f * num3 - 16f) / num2));
		float num7 = ((num5 > num) ? (num5 * num5 * num5) : ((116f * num5 - 16f) / num2));
		return (0.950489f * num6, item, 1.08884f * num7);
	}

	private static Color32 XYZToRgb(float x, float y, float z)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		float num = 3.24097f * x - 1.5373832f * y - 0.49861076f * z;
		float num2 = -0.96924365f * x + 1.8759675f * y + 0.04155506f * z;
		float num3 = 0.05563008f * x - 0.20397696f * y + 1.0569715f * z;
		float num4 = ((num <= 0.0031308f) ? (12.92f * num) : (1.055f * Mathf.Pow(num, 5f / 12f) - 0.055f));
		float num5 = ((num2 <= 0.0031308f) ? (12.92f * num2) : (1.055f * Mathf.Pow(num2, 5f / 12f) - 0.055f));
		float num6 = ((num3 <= 0.0031308f) ? (12.92f * num3) : (1.055f * Mathf.Pow(num3, 5f / 12f) - 0.055f));
		return Color32.op_Implicit(new Color(num4, num5, num6, 255f));
	}

	private static Color32 Lab8ToRgb(byte l, byte a, byte b)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		var (x, y, z) = Lab8ToXYZ(l, (sbyte)a, (sbyte)b);
		return XYZToRgb(x, y, z);
	}
}
