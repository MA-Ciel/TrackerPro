using System;

namespace TrackerPro;

public class StatusOrPoller<T> : StatusOr<OutputStreamPoller<T>>
{
	private Status _status;

	public override Status status
	{
		get
		{
			if (_status == null || _status.isDisposed)
			{
				UnsafeNativeMethods.mp_StatusOrPoller__status(base.mpPtr, out var intPtr).Assert();
				GC.KeepAlive(this);
				_status = new Status(intPtr);
			}
			return _status;
		}
	}

	public StatusOrPoller(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_StatusOrPoller__delete(base.ptr);
	}

	public override bool Ok()
	{
		return SafeNativeMethods.mp_StatusOrPoller__ok(base.mpPtr);
	}

	public override OutputStreamPoller<T> Value()
	{
		UnsafeNativeMethods.mp_StatusOrPoller__value(base.mpPtr, out var poller).Assert();
		Dispose();
		return new OutputStreamPoller<T>(poller);
	}
}
