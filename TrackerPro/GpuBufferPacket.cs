using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class GpuBufferPacket : Packet<GpuBuffer>
{
	public GpuBufferPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public GpuBufferPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public GpuBufferPacket(GpuBuffer gpuBuffer)
	{
		UnsafeNativeMethods.mp__MakeGpuBufferPacket__Rgb(gpuBuffer.mpPtr, out var packet).Assert();
		gpuBuffer.Dispose();
		base.ptr = packet;
	}

	public GpuBufferPacket(GpuBuffer gpuBuffer, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeGpuBufferPacket_At__Rgb_Rts(gpuBuffer.mpPtr, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		gpuBuffer.Dispose();
		base.ptr = packet;
	}

	public GpuBufferPacket At(Timestamp timestamp)
	{
		return At<GpuBufferPacket>(timestamp);
	}

	public override GpuBuffer Get()
	{
		UnsafeNativeMethods.mp_Packet__GetGpuBuffer(base.mpPtr, out var gpuBuffer).Assert();
		GC.KeepAlive(this);
		return new GpuBuffer(gpuBuffer, isOwner: false);
	}

	public override StatusOr<GpuBuffer> Consume()
	{
		UnsafeNativeMethods.mp_Packet__ConsumeGpuBuffer(base.mpPtr, out var statusOrGpuBuffer).Assert();
		GC.KeepAlive(this);
		return new StatusOrGpuBuffer(statusOrGpuBuffer);
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsGpuBuffer(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
