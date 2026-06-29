using System;
using AOT;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace TrackerPro;

public class ImageFrame : MpResourceHandle
{
	public delegate void Deleter(IntPtr ptr);

	private delegate MpReturnCode CopyToBufferHandler(IntPtr ptr, IntPtr buffer, int bufferSize);

	public static readonly uint DefaultAlignmentBoundary = 16u;

	public static readonly uint GlDefaultAlignmentBoundary = 4u;

	public ImageFrame()
	{
		UnsafeNativeMethods.mp_ImageFrame__(out var imageFrame).Assert();
		base.ptr = imageFrame;
	}

	public ImageFrame(IntPtr imageFramePtr, bool isOwner = true)
		: base(imageFramePtr, isOwner)
	{
	}

	public ImageFrame(ImageFormat.Types.Format format, int width, int height)
		: this(format, width, height, DefaultAlignmentBoundary)
	{
	}

	public ImageFrame(ImageFormat.Types.Format format, int width, int height, uint alignmentBoundary)
	{
		UnsafeNativeMethods.mp_ImageFrame__ui_i_i_ui(format, width, height, alignmentBoundary, out var imageFrame).Assert();
		base.ptr = imageFrame;
	}

	public ImageFrame(ImageFormat.Types.Format format, int width, int height, int widthStep, IntPtr pixelData, Deleter deleter)
	{
		UnsafeNativeMethods.mp_ImageFrame__ui_i_i_i_Pui8_PF(format, width, height, widthStep, pixelData, deleter, out var imageFrame).Assert();
		base.ptr = imageFrame;
	}

	public unsafe ImageFrame(ImageFormat.Types.Format format, int width, int height, int widthStep, NativeArray<byte> pixelData, Deleter deleter)
		: this(format, width, height, widthStep, (IntPtr)NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<byte>(pixelData), deleter)
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)


	public ImageFrame(ImageFormat.Types.Format format, int width, int height, int widthStep, NativeArray<byte> pixelData)
		: this(format, width, height, widthStep, pixelData, VoidDeleter)
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)


	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_ImageFrame__delete(base.ptr);
	}

	[MonoPInvokeCallback(typeof(Deleter))]
	private static void VoidDeleter(IntPtr _)
	{
	}

	public static int NumberOfChannelsForFormat(ImageFormat.Types.Format format)
	{
		switch (format)
		{
		case ImageFormat.Types.Format.Srgb:
		case ImageFormat.Types.Format.Srgb48:
			return 3;
		case ImageFormat.Types.Format.Srgba:
		case ImageFormat.Types.Format.Srgba64:
		case ImageFormat.Types.Format.Sbgra:
			return 4;
		case ImageFormat.Types.Format.Gray8:
		case ImageFormat.Types.Format.Gray16:
			return 1;
		case ImageFormat.Types.Format.Vec32F1:
			return 1;
		case ImageFormat.Types.Format.Vec32F2:
			return 2;
		case ImageFormat.Types.Format.Lab8:
			return 3;
		default:
			return 0;
		}
	}

	public static int ChannelSizeForFormat(ImageFormat.Types.Format format)
	{
		switch (format)
		{
		case ImageFormat.Types.Format.Srgb:
		case ImageFormat.Types.Format.Srgba:
		case ImageFormat.Types.Format.Sbgra:
			return 1;
		case ImageFormat.Types.Format.Srgb48:
		case ImageFormat.Types.Format.Srgba64:
			return 2;
		case ImageFormat.Types.Format.Gray8:
			return 1;
		case ImageFormat.Types.Format.Gray16:
			return 2;
		case ImageFormat.Types.Format.Vec32F1:
		case ImageFormat.Types.Format.Vec32F2:
			return 4;
		case ImageFormat.Types.Format.Lab8:
			return 1;
		default:
			return 0;
		}
	}

	public static int ByteDepthForFormat(ImageFormat.Types.Format format)
	{
		switch (format)
		{
		case ImageFormat.Types.Format.Srgb:
		case ImageFormat.Types.Format.Srgba:
		case ImageFormat.Types.Format.Sbgra:
			return 1;
		case ImageFormat.Types.Format.Srgb48:
		case ImageFormat.Types.Format.Srgba64:
			return 2;
		case ImageFormat.Types.Format.Gray8:
			return 1;
		case ImageFormat.Types.Format.Gray16:
			return 2;
		case ImageFormat.Types.Format.Vec32F1:
		case ImageFormat.Types.Format.Vec32F2:
			return 4;
		case ImageFormat.Types.Format.Lab8:
			return 1;
		default:
			return 0;
		}
	}

	public bool IsEmpty()
	{
		return SafeNativeMethods.mp_ImageFrame__IsEmpty(base.mpPtr);
	}

	public bool IsContiguous()
	{
		return SafeNativeMethods.mp_ImageFrame__IsContiguous(base.mpPtr);
	}

	public bool IsAligned(uint alignmentBoundary)
	{
		SafeNativeMethods.mp_ImageFrame__IsAligned__ui(base.mpPtr, alignmentBoundary, out var value).Assert();
		GC.KeepAlive(this);
		return value;
	}

	public ImageFormat.Types.Format Format()
	{
		return SafeNativeMethods.mp_ImageFrame__Format(base.mpPtr);
	}

	public int Width()
	{
		return SafeNativeMethods.mp_ImageFrame__Width(base.mpPtr);
	}

	public int Height()
	{
		return SafeNativeMethods.mp_ImageFrame__Height(base.mpPtr);
	}

	public int ChannelSize()
	{
		return ChannelSizeForFormat(Format());
	}

	public int NumberOfChannels()
	{
		return NumberOfChannelsForFormat(Format());
	}

	public int ByteDepth()
	{
		return ByteDepthForFormat(Format());
	}

	public int WidthStep()
	{
		return SafeNativeMethods.mp_ImageFrame__WidthStep(base.mpPtr);
	}

	public IntPtr MutablePixelData()
	{
		return SafeNativeMethods.mp_ImageFrame__MutablePixelData(base.mpPtr);
	}

	public int PixelDataSize()
	{
		return Height() * WidthStep();
	}

	public int PixelDataSizeStoredContiguously()
	{
		return Width() * Height() * ByteDepth() * NumberOfChannels();
	}

	public void SetToZero()
	{
		UnsafeNativeMethods.mp_ImageFrame__SetToZero(base.mpPtr).Assert();
		GC.KeepAlive(this);
	}

	public void SetAlignmentPaddingAreas()
	{
		UnsafeNativeMethods.mp_ImageFrame__SetAlignmentPaddingAreas(base.mpPtr).Assert();
		GC.KeepAlive(this);
	}

	public void CopyToBuffer(byte[] buffer)
	{
		CopyToBuffer(UnsafeNativeMethods.mp_ImageFrame__CopyToBuffer__Pui8_i, buffer);
	}

	public void CopyToBuffer(ushort[] buffer)
	{
		CopyToBuffer(UnsafeNativeMethods.mp_ImageFrame__CopyToBuffer__Pui16_i, buffer);
	}

	public void CopyToBuffer(float[] buffer)
	{
		CopyToBuffer(UnsafeNativeMethods.mp_ImageFrame__CopyToBuffer__Pf_i, buffer);
	}

	private unsafe void CopyToBuffer<T>(CopyToBufferHandler handler, T[] buffer) where T : unmanaged
	{
		fixed (T* ptr = buffer)
		{
			handler(base.mpPtr, (IntPtr)ptr, buffer.Length).Assert();
		}
		GC.KeepAlive(this);
	}
}
