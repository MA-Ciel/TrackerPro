using System;

namespace TrackerPro;

public class GlSyncPoint : MpResourceHandle
{
	private class SharedPtr : SharedPtrHandle
	{
		public SharedPtr(IntPtr ptr)
			: base(ptr)
		{
		}

		protected override void DeleteMpPtr()
		{
			UnsafeNativeMethods.mp_GlSyncToken__delete(base.ptr);
		}

		public override IntPtr Get()
		{
			return SafeNativeMethods.mp_GlSyncToken__get(base.mpPtr);
		}

		public override void Reset()
		{
			UnsafeNativeMethods.mp_GlSyncToken__reset(base.mpPtr);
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

	public GlSyncPoint(IntPtr ptr)
	{
		_sharedPtrHandle = new SharedPtr(ptr);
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

	public void Wait()
	{
		UnsafeNativeMethods.mp_GlSyncPoint__Wait(base.mpPtr).Assert();
	}

	public void WaitOnGpu()
	{
		UnsafeNativeMethods.mp_GlSyncPoint__WaitOnGpu(base.mpPtr).Assert();
	}

	public bool IsReady()
	{
		UnsafeNativeMethods.mp_GlSyncPoint__IsReady(base.mpPtr, out var value).Assert();
		GC.KeepAlive(this);
		return value;
	}

	public GlContext GetContext()
	{
		UnsafeNativeMethods.mp_GlSyncPoint__GetContext(base.mpPtr, out var sharedGlContext).Assert();
		GC.KeepAlive(this);
		return new GlContext(sharedGlContext);
	}
}
