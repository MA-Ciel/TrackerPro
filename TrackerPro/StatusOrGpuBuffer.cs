using System;

namespace TrackerPro;

public class StatusOrGpuBuffer : StatusOr<GpuBuffer>
{
	private Status _status;

	public override Status status
	{
		get
		{
			if (_status == null || _status.isDisposed)
			{
				UnsafeNativeMethods.mp_StatusOrGpuBuffer__status(base.mpPtr, out var intPtr).Assert();
				GC.KeepAlive(this);
				_status = new Status(intPtr);
			}
			return _status;
		}
	}

	public StatusOrGpuBuffer(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_StatusOrGpuBuffer__delete(base.ptr);
	}

	public override bool Ok()
	{
		return SafeNativeMethods.mp_StatusOrGpuBuffer__ok(base.mpPtr);
	}

	public override GpuBuffer Value()
	{
		UnsafeNativeMethods.mp_StatusOrGpuBuffer__value(base.mpPtr, out var gpuBuffer).Assert();
		Dispose();
		return new GpuBuffer(gpuBuffer);
	}
}
