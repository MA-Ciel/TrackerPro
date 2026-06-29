using System;

namespace TrackerPro;

public abstract class StatusOr<T> : MpResourceHandle
{
	public abstract Status status { get; }

	public StatusOr(IntPtr ptr)
		: base(ptr)
	{
	}

	public virtual bool Ok()
	{
		return status.Ok();
	}

	public virtual T ValueOr(T defaultValue = default(T))
	{
		if (!Ok())
		{
			return defaultValue;
		}
		return Value();
	}

	public abstract T Value();
}
