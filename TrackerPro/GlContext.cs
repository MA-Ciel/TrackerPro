using System;

namespace TrackerPro;

public class GlContext : MpResourceHandle
{
	private class SharedPtr : SharedPtrHandle
	{
		public SharedPtr(IntPtr ptr, bool isOwner = true)
			: base(ptr, isOwner)
		{
		}

		protected override void DeleteMpPtr()
		{
			UnsafeNativeMethods.mp_SharedGlContext__delete(base.ptr);
		}

		public override IntPtr Get()
		{
			return SafeNativeMethods.mp_SharedGlContext__get(base.mpPtr);
		}

		public override void Reset()
		{
			UnsafeNativeMethods.mp_SharedGlContext__reset(base.mpPtr);
		}
	}

	private SharedPtrHandle _sharedPtrHandle;

	public IntPtr sharedPtr
	{
		get
		{
			if (_sharedPtrHandle != null)
			{
				return _sharedPtrHandle.mpPtr;
			}
			return IntPtr.Zero;
		}
	}

	public int glMajorVersion => SafeNativeMethods.mp_GlContext__gl_major_version(base.mpPtr);

	public int glMinorVersion => SafeNativeMethods.mp_GlContext__gl_minor_version(base.mpPtr);

	public long glFinishCount => SafeNativeMethods.mp_GlContext__gl_finish_count(base.mpPtr);

	public static GlContext GetCurrent()
	{
		UnsafeNativeMethods.mp_GlContext_GetCurrent(out var sharedGlContext).Assert();
		if (!(sharedGlContext == IntPtr.Zero))
		{
			return new GlContext(sharedGlContext);
		}
		return null;
	}

	public GlContext(IntPtr ptr, bool isOwner = true)
		: base(isOwner)
	{
		_sharedPtrHandle = new SharedPtr(ptr, isOwner);
		base.ptr = _sharedPtrHandle.Get();
	}

	protected override void DisposeManaged()
	{
		if (_sharedPtrHandle != null)
		{
			_sharedPtrHandle.Dispose();
			_sharedPtrHandle = null;
		}
		base.DisposeManaged();
	}

	protected override void DeleteMpPtr()
	{
	}

	public bool IsCurrent()
	{
		return SafeNativeMethods.mp_GlContext__IsCurrent(base.mpPtr);
	}
}
