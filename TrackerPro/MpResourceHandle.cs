using System;
using System.Runtime.InteropServices;

namespace TrackerPro;

public abstract class MpResourceHandle : DisposableObject, IMpResourceHandle, IDisposable
{
	protected delegate MpReturnCode StringOutFunc(IntPtr ptr, out IntPtr strPtr);

	private IntPtr _ptr = IntPtr.Zero;

	protected IntPtr ptr
	{
		get
		{
			return _ptr;
		}
		set
		{
			if (value != IntPtr.Zero && OwnsResource())
			{
				throw new InvalidOperationException("This object owns another resource");
			}
			_ptr = value;
		}
	}

	public IntPtr mpPtr
	{
		get
		{
			ThrowIfDisposed();
			return ptr;
		}
	}

	protected MpResourceHandle(bool isOwner = true)
		: this(IntPtr.Zero, isOwner)
	{
	}

	protected MpResourceHandle(IntPtr ptr, bool isOwner = true)
		: base(isOwner)
	{
		this.ptr = ptr;
	}

	public void ReleaseMpResource()
	{
		if (OwnsResource())
		{
			DeleteMpPtr();
		}
		ReleaseMpPtr();
		TransferOwnership();
	}

	public bool OwnsResource()
	{
		if (base.isOwner)
		{
			return IsResourcePresent();
		}
		return false;
	}

	protected override void DisposeUnmanaged()
	{
		if (OwnsResource())
		{
			DeleteMpPtr();
		}
		ReleaseMpPtr();
		base.DisposeUnmanaged();
	}

	protected void ReleaseMpPtr()
	{
		ptr = IntPtr.Zero;
	}

	protected abstract void DeleteMpPtr();

	protected string MarshalStringFromNative(StringOutFunc f)
	{
		f(mpPtr, out var strPtr).Assert();
		GC.KeepAlive(this);
		string? result = Marshal.PtrToStringAnsi(strPtr);
		UnsafeNativeMethods.delete_array__PKc(strPtr);
		return result;
	}

	protected bool IsResourcePresent()
	{
		return ptr != IntPtr.Zero;
	}
}
