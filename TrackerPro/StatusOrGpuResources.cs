using System;

namespace TrackerPro;

public class StatusOrGpuResources : StatusOr<GpuResources>
{
	private Status _status;

	public override Status status
	{
		get
		{
			if (_status == null || _status.isDisposed)
			{
				UnsafeNativeMethods.mp_StatusOrGpuResources__status(base.mpPtr, out var intPtr).Assert();
				GC.KeepAlive(this);
				_status = new Status(intPtr);
			}
			return _status;
		}
	}

	public StatusOrGpuResources(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_StatusOrGpuResources__delete(base.ptr);
	}

	public override bool Ok()
	{
		return SafeNativeMethods.mp_StatusOrGpuResources__ok(base.mpPtr);
	}

	public override GpuResources Value()
	{
		UnsafeNativeMethods.mp_StatusOrGpuResources__value(base.mpPtr, out var gpuResources).Assert();
		Dispose();
		return new GpuResources(gpuResources);
	}
}
