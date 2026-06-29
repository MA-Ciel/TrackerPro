using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class ImageFramePacket : Packet<ImageFrame>
{
	public ImageFramePacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public ImageFramePacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public ImageFramePacket(ImageFrame imageFrame)
	{
		UnsafeNativeMethods.mp__MakeImageFramePacket__Pif(imageFrame.mpPtr, out var packet).Assert();
		imageFrame.Dispose();
		base.ptr = packet;
	}

	public ImageFramePacket(ImageFrame imageFrame, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeImageFramePacket_At__Pif_Rt(imageFrame.mpPtr, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		imageFrame.Dispose();
		base.ptr = packet;
	}

	public ImageFramePacket At(Timestamp timestamp)
	{
		return At<ImageFramePacket>(timestamp);
	}

	public override ImageFrame Get()
	{
		UnsafeNativeMethods.mp_Packet__GetImageFrame(base.mpPtr, out var imageFrame).Assert();
		GC.KeepAlive(this);
		return new ImageFrame(imageFrame, isOwner: false);
	}

	public override StatusOr<ImageFrame> Consume()
	{
		UnsafeNativeMethods.mp_Packet__ConsumeImageFrame(base.mpPtr, out var statusOrImageFrame).Assert();
		GC.KeepAlive(this);
		return new StatusOrImageFrame(statusOrImageFrame);
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsImageFrame(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
