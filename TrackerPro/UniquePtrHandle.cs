using System;

namespace TrackerPro;

public abstract class UniquePtrHandle : MpResourceHandle
{
	protected UniquePtrHandle(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public abstract IntPtr Get();

	public abstract IntPtr Release();
}
