using System;

namespace TrackerPro;

public abstract class SharedPtrHandle : MpResourceHandle
{
	protected SharedPtrHandle(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public abstract IntPtr Get();

	public abstract void Reset();
}
