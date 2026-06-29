using System;

namespace TrackerPro;

public class GpuResources : MpResourceHandle
{
	private class SharedPtr : SharedPtrHandle
	{
		public SharedPtr(IntPtr ptr)
			: base(ptr)
		{
		}

		protected override void DeleteMpPtr()
		{
			UnsafeNativeMethods.mp_SharedGpuResources__delete(base.ptr);
		}

		public override IntPtr Get()
		{
			return SafeNativeMethods.mp_SharedGpuResources__get(base.mpPtr);
		}

		public override void Reset()
		{
			UnsafeNativeMethods.mp_SharedGpuResources__reset(base.mpPtr);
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

	public GpuResources(IntPtr ptr)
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

	public static StatusOrGpuResources Create()
	{
		UnsafeNativeMethods.mp_GpuResources_Create(out var statusOrGpuResources).Assert();
		return new StatusOrGpuResources(statusOrGpuResources);
	}

	public static StatusOrGpuResources Create(IntPtr externalContext)
	{
		UnsafeNativeMethods.mp_GpuResources_Create__Pv(externalContext, out var statusOrGpuResources).Assert();
		return new StatusOrGpuResources(statusOrGpuResources);
	}
}
