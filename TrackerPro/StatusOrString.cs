using System;
using System.Runtime.InteropServices;

namespace TrackerPro;

public class StatusOrString : StatusOr<string>
{
	private Status _status;

	public override Status status
	{
		get
		{
			if (_status == null || _status.isDisposed)
			{
				UnsafeNativeMethods.mp_StatusOrString__status(base.mpPtr, out var intPtr).Assert();
				GC.KeepAlive(this);
				_status = new Status(intPtr);
			}
			return _status;
		}
	}

	public StatusOrString(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_StatusOrString__delete(base.ptr);
	}

	public override bool Ok()
	{
		return SafeNativeMethods.mp_StatusOrString__ok(base.mpPtr);
	}

	public override string Value()
	{
		string result = MarshalStringFromNative(UnsafeNativeMethods.mp_StatusOrString__value);
		Dispose();
		return result;
	}

	public byte[] ValueAsByteArray()
	{
		UnsafeNativeMethods.mp_StatusOrString__bytearray(base.mpPtr, out var value, out var size).Assert();
		GC.KeepAlive(this);
		byte[] array = new byte[size];
		Marshal.Copy(value, array, 0, size);
		UnsafeNativeMethods.delete_array__PKc(value);
		Dispose();
		return array;
	}
}
