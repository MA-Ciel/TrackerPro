using System;

namespace TrackerPro;

public class StatusOrImageFrame : StatusOr<ImageFrame>
{
	private Status _status;

	public override Status status
	{
		get
		{
			if (_status == null || _status.isDisposed)
			{
				UnsafeNativeMethods.mp_StatusOrImageFrame__status(base.mpPtr, out var intPtr).Assert();
				GC.KeepAlive(this);
				_status = new Status(intPtr);
			}
			return _status;
		}
	}

	public StatusOrImageFrame(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_StatusOrImageFrame__delete(base.ptr);
	}

	public override bool Ok()
	{
		return SafeNativeMethods.mp_StatusOrImageFrame__ok(base.mpPtr);
	}

	public override ImageFrame Value()
	{
		UnsafeNativeMethods.mp_StatusOrImageFrame__value(base.mpPtr, out var imageFrame).Assert();
		Dispose();
		return new ImageFrame(imageFrame);
	}
}
