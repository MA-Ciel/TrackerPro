using System;

namespace TrackerPro;

public class GpuBuffer : MpResourceHandle
{
	public GpuBuffer(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_GpuBuffer__delete(base.ptr);
	}

	public GpuBufferFormat Format()
	{
		return SafeNativeMethods.mp_GpuBuffer__format(base.mpPtr);
	}

	public int Width()
	{
		return SafeNativeMethods.mp_GpuBuffer__width(base.mpPtr);
	}

	public int Height()
	{
		return SafeNativeMethods.mp_GpuBuffer__height(base.mpPtr);
	}
}
