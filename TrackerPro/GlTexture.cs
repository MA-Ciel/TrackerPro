using System;

namespace TrackerPro;

public class GlTexture : MpResourceHandle
{
	public int width => SafeNativeMethods.mp_GlTexture__width(base.mpPtr);

	public int height => SafeNativeMethods.mp_GlTexture__height(base.mpPtr);

	public uint target => SafeNativeMethods.mp_GlTexture__target(base.mpPtr);

	public uint name => SafeNativeMethods.mp_GlTexture__name(base.mpPtr);

	public GlTexture()
	{
		UnsafeNativeMethods.mp_GlTexture__(out var glTexture).Assert();
		base.ptr = glTexture;
	}

	public GlTexture(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_GlTexture__delete(base.ptr);
	}

	public void Release()
	{
		UnsafeNativeMethods.mp_GlTexture__Release(base.mpPtr).Assert();
		GC.KeepAlive(this);
	}

	public GpuBuffer GetGpuBufferFrame()
	{
		UnsafeNativeMethods.mp_GlTexture__GetGpuBufferFrame(base.mpPtr, out var gpuBuffer).Assert();
		GC.KeepAlive(this);
		return new GpuBuffer(gpuBuffer);
	}
}
