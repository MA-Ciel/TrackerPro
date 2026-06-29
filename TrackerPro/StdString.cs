using System;

namespace TrackerPro;

public class StdString : MpResourceHandle
{
	public StdString(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public StdString(byte[] bytes)
	{
		UnsafeNativeMethods.std_string__PKc_i(bytes, bytes.Length, out var str).Assert();
		base.ptr = str;
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.std_string__delete(base.ptr);
	}

	public void Swap(StdString str)
	{
		UnsafeNativeMethods.std_string__swap__Rstr(base.mpPtr, str.mpPtr);
		GC.KeepAlive(this);
	}
}
